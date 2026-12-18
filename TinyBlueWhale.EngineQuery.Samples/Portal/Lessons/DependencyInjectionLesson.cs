using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class DependencyInjectionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT o.order_id AS OrderId,o.user_id,o.total,u.email AS UserEmail FROM orders o JOIN users u ON o.user_id=u.user_id WHERE o.total>@min ORDER BY o.total DESC", ("min", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders as o")
                .Join("users as u", "o.user_id", "u.user_id")
                .Select("o.order_id as OrderId", "o.user_id", "o.total", "u.email as UserEmail")
                .Where("o.total", ">", 100)
                .OrderByDesc("o.total");
        }
    }
}
