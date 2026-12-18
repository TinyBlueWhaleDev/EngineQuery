using System.Reflection;

namespace TinyBlueWhale.EngineQuery.Samples.Portal
{
    internal static class Sources
    {
        private static readonly Assembly Assembly = typeof(Sources).Assembly;
        internal static readonly Dictionary<string, string> Files = Assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith("Source/", StringComparison.Ordinal))
            .ToDictionary(n => n[7..], n =>
            {
                using var stream = Assembly.GetManifestResourceStream(n)!;
                using var reader = new StreamReader(stream);
                return reader.ReadToEnd().Replace("\r\n", "\n");
            });

        internal static string Seed(Inputs inputs)
        {
            using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
            foreach (var script in new[] { "schema", "seed" })
            {
                var suffix = $"/{inputs.Provider}/scripts/{script}.sql";
                var key = Assembly.GetManifestResourceNames().Single(n =>
                    n.StartsWith("Seed/") && n.Replace('\\', '/').EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
                using var reader = new StreamReader(Assembly.GetManifestResourceStream(key)!);
                hash.AppendData(System.Text.Encoding.UTF8.GetBytes(reader.ReadToEnd().Replace("\r\n", "\n")));
            }
            return Convert.ToHexString(hash.GetHashAndReset())[..12];
        }

        internal static int Lines(string text) => text.Split('\n')
            .Count(l => !string.IsNullOrWhiteSpace(l) && !l.TrimStart().StartsWith("//", StringComparison.Ordinal));

        private static string ExtractMethod(string source, string signature)
        {
            int start = source.IndexOf(signature, StringComparison.Ordinal);
            if (start < 0)
                throw new InvalidOperationException($"Missing example method {signature}.");

            int lineStart = source.LastIndexOf('\n', start) + 1;
            string indentation = source[lineStart..start];
            string closingLine = "\n" + indentation + "}";
            int end = source.IndexOf(closingLine, start, StringComparison.Ordinal);
            if (end < 0)
                throw new InvalidOperationException($"Incomplete example method {signature}.");

            return source[start..(end + closingLine.Length)].Replace("\n" + indentation, "\n");
        }

        internal static string[] Queries(Lesson lesson, Inputs inputs)
        {
            var comparison = Files[lesson.Id + "Lesson.cs"];
            var validator = Files[lesson.Validator.Name + ".cs"];
            return
            [
                ExtractMethod(validator, "private static GeneratedSqlQuery " + lesson.MethodFor(inputs)),
                ExtractMethod(comparison, "internal static Statement BuildRawSql("),
                ExtractMethod(comparison, "internal static Query BuildSqlKataQuery(")
            ];
        }

        internal static string[] SetupFiles(Lesson l, int index)
        {
            var names = new List<string> { "Setup.cs", "Comparison.cs", "Program.cs" };
            if (index == 0)
            {
                names.Add("ProfileDispatch.cs");
                names.Add("ProviderQueryBuilderFactory.cs");
                names.Add("ProviderMetadataFactory.cs");
            }
            return names.Distinct().ToArray();
        }
    }
}
