using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class JoinProjectionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT u.user_id AS UserId, u.email, o.order_id AS OrderId, o.user_id AS OrderUserId, o.total, oi.order_item_id AS OrderItemId, oi.quantity FROM users u INNER JOIN orders o ON u.user_id=o.user_id LEFT JOIN order_items oi ON o.order_id=oi.order_id");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Join("orders as o", "u.user_id", "o.user_id")
                .LeftJoin("order_items as oi", "o.order_id", "oi.order_id")
                .Select("u.user_id as UserId", "u.email", "o.order_id as OrderId", "o.user_id as OrderUserId", "o.total", "oi.order_item_id as OrderItemId", "oi.quantity");
        }
    }
}
