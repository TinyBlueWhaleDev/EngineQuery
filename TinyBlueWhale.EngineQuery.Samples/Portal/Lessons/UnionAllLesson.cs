using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class UnionAllLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id,email FROM users WHERE user_id>@u UNION ALL SELECT archived_user_id,email FROM archived_users WHERE archived_user_id>@a", ("u", 10), ("a", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id", "email")
                .Where("user_id", ">", 10)
                .UnionAll(new Query("archived_users")
                .Select("archived_user_id", "email")
                .Where("archived_user_id", ">", 100));
        }
    }
}
