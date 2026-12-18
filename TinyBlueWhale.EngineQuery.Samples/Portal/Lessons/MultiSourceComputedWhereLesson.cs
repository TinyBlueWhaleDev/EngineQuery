using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class MultiSourceComputedWhereLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT u.user_id AS UserId, u.email FROM users u INNER JOIN orders o ON u.user_id=o.user_id LEFT JOIN order_items oi ON o.order_id=oi.order_id WHERE o.user_id=u.user_id AND o.total>@min AND oi.order_id=o.order_id AND oi.quantity<@max", ("min", 10), ("max", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Join("orders as o", "u.user_id", "o.user_id")
                .LeftJoin("order_items as oi", "o.order_id", "oi.order_id")
                .Select("u.user_id as UserId", "u.email")
                .WhereColumns("o.user_id", "=", "u.user_id")
                .Where("o.total", ">", 10)
                .WhereColumns("oi.order_id", "=", "o.order_id")
                .Where("oi.quantity", "<", 100);
        }
    }
}
