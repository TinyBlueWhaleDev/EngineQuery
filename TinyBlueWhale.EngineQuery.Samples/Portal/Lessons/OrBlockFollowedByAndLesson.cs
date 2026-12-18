using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class OrBlockFollowedByAndLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id AS UserId, email FROM users WHERE (user_id=@id OR email=@admin) AND user_id>@zero", ("id", 10), ("admin", "admin@test.com"), ("zero", 0));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .Where(g => g
                .Where("user_id", 10)
                .OrWhere("email", "admin@test.com"))
                .Where("user_id", ">", 0);
        }
    }
}
