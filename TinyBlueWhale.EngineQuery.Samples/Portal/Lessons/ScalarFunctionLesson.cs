using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class ScalarFunctionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement($"SELECT user_id AS UserId, UPPER(email) AS NormalizedEmail, {inputs.LengthFunction}(email) AS EmailLength, TRIM(email) AS TrimmedEmail FROM users");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId")
                .SelectRaw(inputs.IsSqlServer ? "UPPER(email) AS NormalizedEmail, LEN(email) AS EmailLength, TRIM(email) AS TrimmedEmail" : "UPPER(email) AS NormalizedEmail, LENGTH(email) AS EmailLength, TRIM(email) AS TrimmedEmail");
        }
    }
}
