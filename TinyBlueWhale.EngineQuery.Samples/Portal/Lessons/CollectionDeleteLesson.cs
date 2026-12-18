using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class CollectionDeleteLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("DELETE FROM users WHERE user_id NOT IN @ids", ("ids", new[] { 10, 20, 30 }));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .WhereNotIn("user_id", new[] { 10, 20, 30 })
                .AsDelete();
        }
    }
}
