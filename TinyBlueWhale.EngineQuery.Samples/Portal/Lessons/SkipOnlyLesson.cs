using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class SkipOnlyLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            var page = inputs.Provider switch
            {
                "SqlServer" => " OFFSET @skip ROWS",
                "PostgreSql" => " OFFSET @skip",
                "MySql" => " LIMIT 18446744073709551615 OFFSET @skip",
                _ => throw new NotSupportedException(inputs.Provider)
            };
            return new Statement("SELECT user_id AS UserId, email FROM users ORDER BY user_id" + page, ("skip", 20));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .OrderBy("user_id")
                .Offset(20);
        }
    }
}
