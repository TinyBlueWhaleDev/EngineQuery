namespace TinyBlueWhale.EngineQuery.Samples.Portal
{
    internal static class Checks
    {
        public static int Run()
        {
            int failures = 0;
            foreach (var lesson in Catalog.All)
                foreach (var profile in Catalog.Profiles)
                {
                    var inputs = new Inputs(profile);
                    var results = Comparison.Preview(lesson, inputs);
                    if (results[0].State != (lesson.Invalid ? "Rejected" : "Preview") ||
                        results.Skip(1).Any(r => r.State != "Preview") ||
                        !Sources.Queries(lesson, inputs)[0].Contains(".Build()")) { Console.WriteLine(lesson.Id + profile); failures++; }
                    _ = Sources.Seed(inputs);
                }
            Console.WriteLine($"{Catalog.All.Length} examples, {Catalog.Profiles.Length} profiles, {failures} failures");
            return failures;
        }
    }
}
