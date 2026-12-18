using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class DerivedTableLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT UserId,TotalAmount,OrderCount FROM (SELECT user_id AS UserId, SUM(total) AS TotalAmount, COUNT(order_id) AS OrderCount FROM orders GROUP BY user_id) summary WHERE TotalAmount>@min ORDER BY TotalAmount DESC", ("min", 500));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query().From(new Query("orders")
                .Select("user_id as UserId")
                .SelectSum("total as TotalAmount")
                .SelectCount("order_id as OrderCount")
                .GroupBy("user_id").As("summary"))
                .Select("UserId", "TotalAmount", "OrderCount")
                .Where("TotalAmount", ">", 500)
                .OrderByDesc("TotalAmount");
        }
    }
}
