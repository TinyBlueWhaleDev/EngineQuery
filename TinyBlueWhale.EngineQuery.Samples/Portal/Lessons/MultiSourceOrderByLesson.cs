using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class MultiSourceOrderByLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT * FROM users u INNER JOIN orders o ON u.user_id=o.user_id LEFT JOIN order_items oi ON o.order_id=oi.order_id ORDER BY o.total DESC,o.user_id DESC,u.email,oi.quantity DESC");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Join("orders as o", "u.user_id", "o.user_id")
                .LeftJoin("order_items as oi", "o.order_id", "oi.order_id")
                .OrderByDesc("o.total", "o.user_id")
                .OrderBy("u.email")
                .OrderByDesc("oi.quantity");
        }
    }
}
