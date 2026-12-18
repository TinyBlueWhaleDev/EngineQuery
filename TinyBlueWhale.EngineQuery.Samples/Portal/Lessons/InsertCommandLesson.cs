using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class InsertCommandLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("INSERT INTO users (email) VALUES (@email)", ("email", "admin@test.com"));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .AsInsert(new { email = "admin@test.com" });
        }
    }
}
