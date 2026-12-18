using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class UnionAllMismatchLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id,email FROM users UNION ALL SELECT email FROM archived_users");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id", "email")
                .UnionAll(new Query("archived_users")
                .Select("email"));
        }
    }
}
