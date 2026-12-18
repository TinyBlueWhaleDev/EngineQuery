using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class FluentSelectLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id,email,is_active FROM users WHERE is_active=@active ORDER BY user_id", ("active", true));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id", "email", "is_active")
                .Where("is_active", true)
                .OrderBy("user_id");
        }
    }
}
