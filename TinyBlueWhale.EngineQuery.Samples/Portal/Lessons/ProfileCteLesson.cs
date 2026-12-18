using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class ProfileCteLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("WITH order_summary AS (SELECT user_id AS UserId FROM orders) SELECT UserId FROM order_summary");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("order_summary")
                .With("order_summary", new Query("orders")
                .Select("user_id as UserId"))
                .Select("UserId");
        }
    }
}
