using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class MultipleOrGroupsLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id AS UserId, email FROM users WHERE (user_id=@id OR email=@admin OR email=@support) AND (user_id>@zero OR user_id<@max)", ("id", 1), ("admin", "admin@test.com"), ("support", "support@test.com"), ("zero", 0), ("max", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .Where(g => g
                .Where("user_id", 1)
                .OrWhere("email", "admin@test.com")
                .OrWhere("email", "support@test.com"))
                .Where(g => g
                .Where("user_id", ">", 0)
                .OrWhere("user_id", "<", 100));
        }
    }
}
