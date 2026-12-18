using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class TrailingOrLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id AS UserId, email FROM users WHERE user_id=@id AND (user_id>@zero OR email=@admin)", ("id", 1), ("admin", "admin@test.com"), ("zero", 0));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .Where("user_id", 1)
                .Where(g => g
                .Where("user_id", ">", 0)
                .OrWhere("email", "admin@test.com"));
        }
    }
}
