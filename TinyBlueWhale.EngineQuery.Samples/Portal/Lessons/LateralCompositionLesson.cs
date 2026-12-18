using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class LateralCompositionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            var join = inputs.IsSqlServer ? "CROSS APPLY" : "CROSS JOIN LATERAL";
            var one = inputs.IsSqlServer ? " OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY" : " LIMIT 1";
            var page = inputs.IsSqlServer ? " OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY" : " LIMIT 10";
            return new Statement($"SELECT u.user_id AS UserId,u.email FROM users u {join} (SELECT o.order_id AS OrderId,o.user_id,o.total FROM orders o WHERE o.user_id=u.user_id ORDER BY o.total DESC{one}) latest_order WHERE u.is_active=@active ORDER BY u.user_id{page}", ("active", true));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            var op = inputs.IsSqlServer ? "CROSS APPLY" : "CROSS JOIN LATERAL";
            var top = inputs.IsSqlServer ? "TOP (1) " : "";
            var tail = inputs.IsSqlServer ? "" : " LIMIT 1";
            return new Query().FromRaw($"users u {op} (SELECT {top}order_id,user_id,total FROM orders WHERE user_id=u.user_id ORDER BY total DESC{tail}) latest_order")
                .Select("u.user_id as UserId", "u.email")
                .Where("u.is_active", true)
                .OrderBy("u.user_id")
                .Limit(10);
        }
    }
}
