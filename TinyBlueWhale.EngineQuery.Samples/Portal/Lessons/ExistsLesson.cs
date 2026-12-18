using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class ExistsLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT u.user_id AS UserId,u.email FROM users u WHERE EXISTS (SELECT 1 FROM orders o WHERE o.total>@min)", ("min", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Select("u.user_id as UserId", "u.email")
                .WhereExists(new Query("orders as o")
                .Where("o.total", ">", 100));
        }
    }
}
