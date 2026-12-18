using Dapper;
using Query = SqlKata.Query;
using SqlKata.Compilers;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using TinyBlueWhale.EngineQuery.Abstractions.Models;

namespace TinyBlueWhale.EngineQuery.Samples.Portal
{
    internal record Binding(int Ordinal, string Name, object? Value, string? Clr, string? Db = null);
    internal sealed class ColumnResult(string name, string version, string mode)
    {
        public string Name => name;
        public string Version => version;
        public string Mode { get; } = mode;
        public string Sql { get; set; } = "";
        public string? BoundSql { get; set; }
        public List<Binding> Parameters { get; } = [];
        public List<Binding> Bound { get; } = [];
        public string[] Columns { get; set; } = [];
        public List<object?[]> Rows { get; } = [];
        public string State { get; set; } = "Preview";
        public string? Error { get; set; }
        public double? ConstructionMs { get; set; }
        public double? CompilationMs { get; set; }
        public double? PreparationMs { get; set; }
        public double? ReaderMs { get; set; }
        public double? FetchMs { get; set; }
        public double? TotalMs { get; set; }
        [JsonIgnore] public DynamicParameters Args { get; set; } = null!;
    }

    internal static class Comparison
    {
        private static double ElapsedMilliseconds(long start) => Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        private static string VersionOf<T>() => typeof(T).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]
            ?? typeof(T).Assembly.GetName().Version!.ToString();

        internal static string? Connection(Inputs inputs) =>
            Environment.GetEnvironmentVariable("ENGINEQUERY_DEMO_" + inputs.Provider.ToUpperInvariant());

        internal static ColumnResult[] Preview(Lesson lesson, Inputs inputs)
        {
            return
            [
                PreviewStatement(lesson, inputs, new("EngineQuery", VersionOf<GeneratedSqlQuery>(), "Native support"), BuildEngineQuery),
                PreviewStatement(lesson, inputs, new("Handwritten SQL", VersionOf<DynamicParameters>(), "Manual implementation"), BuildRawSql),
                PreviewStatement(lesson, inputs, new("SqlKata", VersionOf<Query>(), lesson.KataMode), BuildSqlKataQuery)
            ];
        }

        private static ColumnResult PreviewStatement(Lesson lesson, Inputs inputs, ColumnResult result,
            Func<Lesson, Inputs, ColumnResult, long, Statement> build)
        {
            if (!lesson.Profiles.Contains(inputs.Profile) || result.Mode == "Not supported")
            {
                result.State = "Unavailable";
                return result;
            }

            var start = Stopwatch.GetTimestamp();
            try
            {
                var statement = build(lesson, inputs, result, start);
                PrepareParameters(result, statement);
            }
            catch (Exception ex)
            {
                result.State = "Rejected";
                result.Error = lesson.Invalid ? ex.Message.Split('\n')[0] : ex.GetType().Name;
                if (!lesson.Invalid && Environment.GetCommandLineArgs().Contains("--check"))
                    Console.Error.WriteLine($"{lesson.Id} {inputs.Profile} {result.Name} {ex.Message}");
            }
            result.TotalMs = ElapsedMilliseconds(start);
            return result;
        }

        private static Statement BuildEngineQuery(Lesson lesson, Inputs inputs, ColumnResult result, long start)
        {
            var sql = ProfileDispatch.Build(lesson, inputs);
            result.ConstructionMs = ElapsedMilliseconds(start);
            return new Statement(sql.CommandText, sql.Parameters.Select(p => (p.Name, p.Value)).ToArray());
        }

        private static Statement BuildRawSql(Lesson lesson, Inputs inputs, ColumnResult result, long start)
        {
            var statement = lesson.BuildRawSql(inputs);
            result.ConstructionMs = ElapsedMilliseconds(start);
            return statement;
        }

        private static Statement BuildSqlKataQuery(Lesson lesson, Inputs inputs, ColumnResult result, long start)
        {
            var query = lesson.BuildSqlKataQuery(inputs);
            result.ConstructionMs = ElapsedMilliseconds(start);
            var compile = Stopwatch.GetTimestamp();
            Compiler compiler = inputs.Provider switch
            {
                "SqlServer" => new SqlServerCompiler(),
                "PostgreSql" => new PostgresCompiler(),
                "MySql" => new MySqlCompiler(),
                _ => throw new NotSupportedException(inputs.Provider)
            };
            var sql = compiler.Compile(query);
            var text = sql.Sql;
            if (lesson.Id == "Tree" && !inputs.IsSqlServer)
            {
                if (!text.StartsWith("WITH ", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Unexpected CTE header.");
                text = "WITH RECURSIVE " + text[5..];
            }
            result.CompilationMs = ElapsedMilliseconds(compile);
            return new Statement(text, sql.NamedBindings.Select(p => (p.Key, (object?)p.Value)).ToArray());
        }

        private static void PrepareParameters(ColumnResult result, Statement statement)
        {
            result.Sql = statement.Sql;
            var prepare = Stopwatch.GetTimestamp();
            result.Args = new DynamicParameters();
            foreach (var (key, value) in statement.Bindings)
            {
                result.Args.Add(key, value);
                result.Parameters.Add(new(result.Parameters.Count, key, value, value?.GetType().FullName));
            }
            result.PreparationMs = ElapsedMilliseconds(prepare);
        }

        private sealed class Capture(ColumnResult result) : SqlMapper.IDynamicParameters
        {
            public void AddParameters(IDbCommand command, SqlMapper.Identity identity)
            {
                ((SqlMapper.IDynamicParameters)result.Args).AddParameters(command, identity);
                result.BoundSql = command.CommandText;
                foreach (IDbDataParameter p in command.Parameters)
                {
                    var value = p.Value is DBNull ? null : p.Value;
                    result.Bound.Add(new(result.Bound.Count, p.ParameterName, value, value?.GetType().FullName, p.DbType.ToString()));
                }
            }
        }

        private static DbConnection CreateConnection(Inputs inputs, string connection) => inputs.Provider switch
        {
            "SqlServer" => new Microsoft.Data.SqlClient.SqlConnection(connection),
            "PostgreSql" => new Npgsql.NpgsqlConnection(connection),
            "MySql" => new MySqlConnector.MySqlConnection(connection),
            _ => throw new NotSupportedException(inputs.Provider)
        };

        internal static async Task Read(Lesson lesson, Inputs inputs, ColumnResult[] results, CancellationToken token)
        {
            var connection = Connection(inputs);
            if (lesson.Write || lesson.Invalid || !lesson.Profiles.Contains(inputs.Profile) || string.IsNullOrWhiteSpace(connection))
                return;

            await using var db = CreateConnection(inputs, connection);
            await db.OpenAsync(token);
            await using var tx = await db.BeginTransactionAsync(IsolationLevel.Serializable, token);
            foreach (var result in results.Where(r => r.State == "Preview"))
            {
                await ReadStatementAsync(db, tx, result, token);
                if (result.State == "Failed")
                    break; // A failed PostgreSQL command can abort the transaction.
            }
            await tx.RollbackAsync(CancellationToken.None);
        }

        private static async Task ReadStatementAsync(DbConnection db, DbTransaction tx, ColumnResult result, CancellationToken token)
        {
            var start = Stopwatch.GetTimestamp();
            try
            {
                var command = new CommandDefinition(result.Sql, new Capture(result), tx, commandTimeout: 5,
                    cancellationToken: token);
                await using var reader = await db.ExecuteReaderAsync(command);
                result.ReaderMs = ElapsedMilliseconds(start);
                var fetch = Stopwatch.GetTimestamp();
                result.Columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToArray();
                while (await reader.ReadAsync(token))
                {
                    if (result.Rows.Count >= 500) throw new InvalidOperationException("Row limit");
                    var values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    result.Rows.Add(values.Select(v => v is DBNull ? null : v).ToArray());
                }
                result.FetchMs = ElapsedMilliseconds(fetch);
                result.State = "Observed";
            }
            catch (Exception ex)
            {
                if (Environment.GetCommandLineArgs().Contains("--record-local"))
                    await Console.Error.WriteLineAsync(ex.Message);
                result.State = "Failed";
                result.Error = ex.GetType().Name;
                result.Rows.Clear();
            }
            finally { result.TotalMs += ElapsedMilliseconds(start); }
        }

        private static string Cell(object? v) => v switch
        {
            null => "null",
            DateTime t => "time:" + t.Ticks,
            DateTimeOffset t => "instant:" + t.UtcTicks,
            decimal or int or long or short or byte or uint or ulong or ushort or sbyte =>
                "number:" + Convert.ToDecimal(v, CultureInfo.InvariantCulture).ToString("G29", CultureInfo.InvariantCulture),
            _ => v.GetType().Name + JsonSerializer.Serialize(v)
        };

        internal static bool? Equivalent(ColumnResult[] results, bool ordered)
        {
            if (results.Length != 3 || results.Any(r => r.State != "Observed")) return null;
            IEnumerable<string> Rows(ColumnResult r)
            {
                var rows = r.Rows.Select(row => JsonSerializer.Serialize(row.Select(Cell)));
                return ordered ? rows : rows.Order(StringComparer.Ordinal);
            }
            return results.Skip(1).All(r => r.Columns.SequenceEqual(results[0].Columns, StringComparer.OrdinalIgnoreCase)
                && Rows(r).SequenceEqual(Rows(results[0])));
        }
    }
}
