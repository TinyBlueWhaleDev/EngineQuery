using Dapper;
using HttpResults = Microsoft.AspNetCore.Http.Results;
using TinyBlueWhale.EngineQuery.Samples.Portal;

namespace TinyBlueWhale.EngineQuery.Samples
{
    internal static class Program
    {
        public static async Task<int> Main(string[] args)
        {
            if (args.Contains("--record-local")) return await Recordings.Record();
            if (args.Contains("--check")) return Checks.Run();

            var builder = WebApplication.CreateBuilder(args);
            builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 8192);
            builder.Services.AddRateLimiter(options =>
            {
                options.AddPolicy("compare", context =>
                    System.Threading.RateLimiting.RateLimitPartition.GetConcurrencyLimiter("all",
                        _ => new() { PermitLimit = 6, QueueLimit = 0 }));
                options.RejectionStatusCode = 429;
            });
            var app = builder.Build();
            app.Use(async (context, next) =>
            {
                context.Response.Headers.ContentSecurityPolicy = "default-src 'self'; style-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'";
                context.Response.Headers.XContentTypeOptions = "nosniff";
                context.Response.Headers.CacheControl = "no-store";
                await next();
            });
            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseRateLimiter();
            app.MapGet("/coverage", () => HttpResults.File(Path.Combine(AppContext.BaseDirectory, "EngineQuery_Playground_Coverage.md"), "text/plain; charset=utf-8"));
            app.MapGet("/api/catalog", () => new
            {
                Catalog.Profiles,
                Lessons = Catalog.All.Select(l => new
                {
                    l.Id,
                    l.Title,
                    l.Group,
                    l.Features,
                    l.Note,
                    l.Profiles,
                    l.Write,
                    l.Ordered,
                    l.KataMode,
                    l.Invalid,
                    Inputs = l.Id == "ConditionalOr" ? new[] { "Filter" } : Array.Empty<string>()
                }),
                Files = Sources.Files.Keys.Order(),
                Dapper = typeof(DynamicParameters).Assembly.GetName().Version?.ToString()
            });
            app.MapGet("/api/source/{file}", (string file) => Sources.Files.TryGetValue(file, out var source)
                ? HttpResults.Text(source) : HttpResults.NotFound());

            app.MapPost("/api/compare/{id}", CompareAsync).RequireRateLimiting("compare");
            await app.RunAsync();
            return 0;
        }

        private static async Task<IResult> CompareAsync(string id, Inputs inputs, bool? execute, CancellationToken token)
        {
            var lesson = Catalog.All.SingleOrDefault(l => l.Id == id);
            if (lesson is null || !inputs.Valid) return HttpResults.BadRequest();
            var supported = lesson.Profiles.Contains(inputs.Profile);
            bool configured = !string.IsNullOrWhiteSpace(Comparison.Connection(inputs));
            bool canRun = supported && configured && !lesson.Write && !lesson.Invalid;
            if (execute == true && !canRun) return HttpResults.BadRequest();

            var results = Comparison.Preview(lesson, inputs);
            if (execute == true)
            {
                await ExecuteAsync(lesson, inputs, results, token);
            }
            var recorded = execute != true && Recordings.Attach(lesson, inputs, results);
            var queries = Sources.Queries(lesson, inputs);
            return HttpResults.Ok(new
            {
                canRun,
                configured,
                supported,
                recorded,
                dataset = "Playground · seed " + Sources.Seed(inputs),
                equivalent = recorded ? true : Comparison.Equivalent(results, lesson.Ordered),
                implementations = results.Select((result, index) =>
                {
                    var setup = Sources.SetupFiles(lesson, index);
                    return new
                    {
                        result,
                        query = queries[index],
                        setup,
                        queryLines = Sources.Lines(queries[index]),
                        setupLines = setup.Sum(n => Sources.Lines(Sources.Files[n]))
                    };
                })
            });
        }

        private static async Task ExecuteAsync(Lesson lesson, Inputs inputs, ColumnResult[] results, CancellationToken token)
        {
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
            deadline.CancelAfter(TimeSpan.FromSeconds(18));
            try { await Comparison.Read(lesson, inputs, results, deadline.Token); }
            catch (Exception ex)
            {
                foreach (var r in results)
                {
                    r.State = "Failed";
                    r.Error = ex.GetType().Name;
                    r.Rows.Clear();
                }
            }
        }
    }
}
