using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class ConditionalOrLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return inputs.Filter
                ? new Statement("SELECT user_id AS UserId, email FROM users WHERE user_id=@id OR email=@email", ("id", 10), ("email", "admin@test.com"))
                : new Statement("SELECT user_id AS UserId, email FROM users WHERE user_id=@id", ("id", 10));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .Where("user_id", 10).When(inputs.Filter, q => q
                .OrWhere("email", "admin@test.com"));
        }
    }
}
