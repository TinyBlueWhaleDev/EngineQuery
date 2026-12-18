using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class IntersectLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT email FROM users WHERE user_id>@u INTERSECT SELECT email FROM archived_users WHERE archived_user_id>@a", ("u", 10), ("a", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("email")
                .Where("user_id", ">", 10).Intersect(new Query("archived_users")
                .Select("email")
                .Where("archived_user_id", ">", 100));
        }
    }
}
