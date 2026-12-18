using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class InSubqueryLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT u.user_id AS UserId,u.email FROM users u WHERE u.user_id IN (SELECT user_id FROM orders o WHERE o.total>@min)", ("min", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Select("u.user_id as UserId", "u.email")
                .WhereIn("u.user_id", new Query("orders as o")
                .Select("o.user_id")
                .Where("o.total", ">", 100));
        }
    }
}
