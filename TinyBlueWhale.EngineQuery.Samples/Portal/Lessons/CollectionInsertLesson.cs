using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class CollectionInsertLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("INSERT INTO orders (user_id) SELECT user_id FROM users WHERE user_id IN @ids", ("ids", new[] { 10, 20, 30 }));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .AsInsert(new[] { "user_id" }, new Query("users")
                .Select("user_id")
                .WhereIn("user_id", new[] { 10, 20, 30 }));
        }
    }
}
