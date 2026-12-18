using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class InsertIdentityLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            var suffix = inputs.Provider switch
            {
                "SqlServer" => "; SELECT CAST(SCOPE_IDENTITY() AS BIGINT)",
                "PostgreSql" => " RETURNING user_id",
                "MySql" => "; SELECT LAST_INSERT_ID()",
                _ => throw new NotSupportedException(inputs.Provider)
            };
            return new Statement("INSERT INTO users (email) VALUES (@email)" + suffix, ("email", "admin@test.com"));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .AsInsert(new { email = "admin@test.com" }, true);
        }
    }
}
