using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class LagLeadWindowFunctionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT order_id AS OrderId,user_id,total,LAG(total,1) OVER (PARTITION BY user_id ORDER BY total) AS PreviousOrderTotal, LEAD(total,1) OVER (PARTITION BY user_id ORDER BY order_id) AS NextOrderTotal FROM orders");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .Select("order_id as OrderId", "user_id", "total")
                .SelectRaw("LAG(total,1) OVER (PARTITION BY user_id ORDER BY total) AS PreviousOrderTotal")
                .SelectRaw("LEAD(total,1) OVER (PARTITION BY user_id ORDER BY order_id) AS NextOrderTotal");
        }
    }
}
