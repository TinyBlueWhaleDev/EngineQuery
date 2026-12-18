using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class GroupByLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT u.user_id AS UserId,u.email,o.user_id FROM users u INNER JOIN orders o ON u.user_id=o.user_id GROUP BY u.user_id,u.email,o.user_id");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users as u")
                .Join("orders as o", "u.user_id", "o.user_id")
                .Select("u.user_id as UserId", "u.email")
                .Select("o.user_id")
                .GroupBy("u.user_id", "u.email", "o.user_id");
        }
    }
}
