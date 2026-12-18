using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class ConsecutiveOrLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id AS UserId, email FROM users WHERE user_id=@id OR email=@admin OR email=@support", ("id", 10), ("admin", "admin@test.com"), ("support", "support@test.com"));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .Where("user_id", 10)
                .OrWhere("email", "admin@test.com")
                .OrWhere("email", "support@test.com");
        }
    }
}
