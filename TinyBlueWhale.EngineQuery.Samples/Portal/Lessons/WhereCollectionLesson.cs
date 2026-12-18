using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class WhereCollectionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT * FROM users WHERE user_id IN @ids AND email NOT IN @blocked", ("ids", new[] { 10, 20, 30 }), ("blocked", new[] { "blocked@test.com", "deleted@test.com" }));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .WhereIn("user_id", new[] { 10, 20, 30 })
                .WhereNotIn("email", new[] { "blocked@test.com", "deleted@test.com" });
        }
    }
}
