using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class ExplicitOrLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id AS UserId, email FROM users WHERE user_id=@id OR email=@admin", ("id", 10), ("admin", "admin@test.com"));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .Where("user_id", 10)
                .OrWhere("email", "admin@test.com");
        }
    }
}
