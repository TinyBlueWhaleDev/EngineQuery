using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class MultiArgumentScalarFunctionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT user_id AS UserId, COALESCE(email,@fallback) AS SafeEmail, CONCAT(email,@suffix) AS EmailLabel FROM users", ("fallback", "NO_EMAIL"), ("suffix", " - ACTIVE"));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId")
                .SelectRaw("COALESCE(email,?) AS SafeEmail, CONCAT(email,?) AS EmailLabel", "NO_EMAIL", " - ACTIVE");
        }
    }
}
