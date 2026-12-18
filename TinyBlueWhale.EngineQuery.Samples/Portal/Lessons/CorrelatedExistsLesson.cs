using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class CorrelatedExistsLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT u.user_id AS UserId,u.email FROM users u WHERE EXISTS (SELECT 1 FROM orders o WHERE o.user_id=u.user_id AND o.total>@min)", ("min", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Select("u.user_id as UserId", "u.email")
                .WhereExists(new Query("orders as o")
                .WhereColumns("o.user_id", "=", "u.user_id")
                .Where("o.total", ">", 100));
        }
    }
}
