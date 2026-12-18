using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class MultipleGroupSourcesLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT u.user_id AS UserId,o.user_id,COUNT(o.order_id) AS OrderCount FROM users u INNER JOIN orders o ON u.user_id=o.user_id GROUP BY u.user_id,o.user_id");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Join("orders as o", "u.user_id", "o.user_id")
                .Select("u.user_id as UserId", "o.user_id")
                .SelectCount("o.order_id as OrderCount")
                .GroupBy("u.user_id", "o.user_id");
        }
    }
}
