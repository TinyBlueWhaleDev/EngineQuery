using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class RankingWindowFunctionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT order_id AS OrderId,user_id,total,ROW_NUMBER() OVER (PARTITION BY user_id ORDER BY total DESC) AS RowNumber, RANK() OVER (PARTITION BY user_id ORDER BY total DESC) AS OrderRank, DENSE_RANK() OVER (PARTITION BY user_id ORDER BY total DESC) AS DenseOrderRank FROM orders");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .Select("order_id as OrderId", "user_id", "total")
                .SelectRaw("ROW_NUMBER() OVER (PARTITION BY user_id ORDER BY total DESC) AS RowNumber")
                .SelectRaw("RANK() OVER (PARTITION BY user_id ORDER BY total DESC) AS OrderRank")
                .SelectRaw("DENSE_RANK() OVER (PARTITION BY user_id ORDER BY total DESC) AS DenseOrderRank");
        }
    }
}
