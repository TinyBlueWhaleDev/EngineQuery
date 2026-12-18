using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class FirstLastValueWindowFunctionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT order_id AS OrderId,user_id,total,FIRST_VALUE(total) OVER (PARTITION BY user_id ORDER BY order_id) AS FirstOrderTotal, LAST_VALUE(total) OVER (PARTITION BY user_id ORDER BY order_id) AS CurrentFrameLastValue FROM orders");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .Select("order_id as OrderId", "user_id", "total")
                .SelectRaw("FIRST_VALUE(total) OVER (PARTITION BY user_id ORDER BY order_id) AS FirstOrderTotal")
                .SelectRaw("LAST_VALUE(total) OVER (PARTITION BY user_id ORDER BY order_id) AS CurrentFrameLastValue");
        }
    }
}
