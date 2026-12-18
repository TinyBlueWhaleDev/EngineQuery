using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class WhereScalarFunctionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement($"SELECT user_id AS UserId, email FROM users WHERE LOWER(email)=@email AND {inputs.LengthFunction}(email)>@n", ("email", "admin@test.com"), ("n", 10));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .WhereRaw("LOWER(email) = ?", "admin@test.com")
                .WhereRaw(inputs.IsSqlServer ? "LEN(email) > ?" : "LENGTH(email) > ?", 10);
        }
    }
}
