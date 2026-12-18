using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class NtileWindowFunctionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT order_id AS OrderId,user_id,total,NTILE(4) OVER (PARTITION BY user_id ORDER BY total DESC) AS OrderQuartile FROM orders");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .Select("order_id as OrderId", "user_id", "total")
                .SelectRaw("NTILE(4) OVER (PARTITION BY user_id ORDER BY total DESC) AS OrderQuartile");
        }
    }
}
