using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class AggregateComputedExpressionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT u.user_id AS UserId,u.email, SUM(o.total*@tax) AS TotalWithTax, AVG(o.total*@tax-@fee) AS AverageFinalAmount, MIN(o.total*@tax) AS MinimumTotalWithTax, MAX(o.total*@tax-@fee) AS MaximumFinalAmount FROM users u INNER JOIN orders o ON u.user_id=o.user_id GROUP BY u.user_id,u.email", ("tax", 1.16m), ("fee", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Join("orders as o", "u.user_id", "o.user_id")
                .Select("u.user_id as UserId", "u.email")
                .SelectRaw("SUM(o.total*?) AS TotalWithTax", 1.16m)
                .SelectRaw("AVG(o.total*?-?) AS AverageFinalAmount", 1.16m, 100)
                .SelectRaw("MIN(o.total*?) AS MinimumTotalWithTax", 1.16m)
                .SelectRaw("MAX(o.total*?-?) AS MaximumFinalAmount", 1.16m, 100)
                .GroupBy("u.user_id", "u.email");
        }
    }
}
