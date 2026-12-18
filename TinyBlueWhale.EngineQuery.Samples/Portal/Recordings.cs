using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TinyBlueWhale.EngineQuery.Samples.Portal
{
    internal static class Recordings
    {
        internal record Snapshot(string Fingerprint, string[] Columns, object?[][] Rows);

        private static readonly Lazy<Dictionary<string, Snapshot>> Data = new(() =>
        {
            using var stream = typeof(Recordings).Assembly.GetManifestResourceStream("RecordedResults");
            return stream == null ? [] : JsonSerializer.Deserialize<Dictionary<string, Snapshot>>(stream)!;
        });

        private static string Key(Lesson lesson, Inputs inputs) => lesson.Id == "ConditionalOr" && !inputs.Filter ? lesson.Id + "Off" : lesson.Id;
        private static string Hash(Inputs inputs, ColumnResult[] results)
        {
            var signature = JsonSerializer.Serialize(results.Select(r => new { Sql = r.Sql.Replace("\r\n", "\n"), r.Parameters }));
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Sources.Seed(inputs) + signature)));
        }

        internal static bool Attach(Lesson lesson, Inputs inputs, ColumnResult[] results)
        {
            if (!inputs.IsSqlServer || lesson.Write || lesson.Invalid || results.Any(r => r.State != "Preview") ||
                !Data.Value.TryGetValue(Key(lesson, inputs), out var snapshot) || snapshot.Fingerprint != Hash(inputs, results)) return false;
            // One shared, representative rowset only after all three implementations agreed.
            foreach (var result in results)
            {
                result.State = "Recorded";
                result.Columns = snapshot.Columns;
                result.Rows.AddRange(snapshot.Rows);
            }
            return true;
        }

        internal static async Task<int> Record()
        {
            var config = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("ENGINEQUERY_DEMO_SQLSERVER"));
            if (!config.DataSource.StartsWith(@"(localdb)\EngineQueryPlaygroundCheck_", StringComparison.OrdinalIgnoreCase)
                || config.InitialCatalog != "EngineQuerySample" || !config.IntegratedSecurity || config.AttachDBFilename.Length != 0)
                throw new InvalidOperationException("Recording requires the isolated Playground fixture.");
            var data = new Dictionary<string, Snapshot>();
            int failures = 0;
            foreach (var lesson in Catalog.All.Where(lesson => !lesson.Write && !lesson.Invalid))
                foreach (var filter in lesson.Id == "ConditionalOr" ? new[] { true, false } : new[] { true })
                {
                    var inputs = new Inputs(Filter: filter);
                    var results = Comparison.Preview(lesson, inputs);
                    await Comparison.Read(lesson, inputs, results, CancellationToken.None);
                    if (Comparison.Equivalent(results, lesson.Ordered) != true)
                    {
                        failures++;
                        Console.WriteLine(lesson.Id + " " + string.Join(" / ", results.Select(r => r.State + ":" + string.Join(",", r.Columns) + ":" + r.Rows.Count + JsonSerializer.Serialize(r.Rows.FirstOrDefault()))));
                        Console.WriteLine(results[0].Sql);
                        continue;
                    }
                    data.Add(Key(lesson, inputs), new(Hash(inputs, results), results[0].Columns, results[0].Rows.ToArray()));
                }
            Console.WriteLine($"{data.Count} equivalent, {failures} failures");
            if (failures == 0)
                await File.WriteAllTextAsync("TinyBlueWhale.EngineQuery.Samples/Portal/RecordedResults.json", JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            return failures;
        }
    }
}
