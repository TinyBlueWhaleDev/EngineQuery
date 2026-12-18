using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class CommonTableExpressionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("WITH order_summary AS (SELECT user_id AS UserId, SUM(total) AS TotalAmount, COUNT(order_id) AS OrderCount FROM orders GROUP BY user_id) SELECT UserId,TotalAmount,OrderCount FROM order_summary WHERE TotalAmount>@min ORDER BY TotalAmount DESC", ("min", 500));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("order_summary")
                .With("order_summary", new Query("orders")
                .Select("user_id as UserId")
                .SelectSum("total as TotalAmount")
                .SelectCount("order_id as OrderCount")
                .GroupBy("user_id"))
                .Select("UserId", "TotalAmount", "OrderCount")
                .Where("TotalAmount", ">", 500)
                .OrderByDesc("TotalAmount");
        }
    }
}
