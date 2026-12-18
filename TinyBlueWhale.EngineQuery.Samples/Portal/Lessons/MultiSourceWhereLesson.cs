using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class MultiSourceWhereLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT * FROM users u INNER JOIN orders o ON u.user_id=o.user_id LEFT JOIN order_items oi ON o.order_id=oi.order_id WHERE u.is_active=@active AND o.total>@min AND oi.quantity>@q", ("active", true), ("min", 100), ("q", 2));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Join("orders as o", "u.user_id", "o.user_id")
                .LeftJoin("order_items as oi", "o.order_id", "oi.order_id")
                .Where("u.is_active", true)
                .Where("o.total", ">", 100)
                .Where("oi.quantity", ">", 2);
        }
    }
}
