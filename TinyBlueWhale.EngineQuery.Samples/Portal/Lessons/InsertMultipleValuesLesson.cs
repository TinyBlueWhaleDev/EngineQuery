using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class InsertMultipleValuesLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("INSERT INTO users (email,is_active) VALUES (@email,@active)", ("email", "admin@test.com"), ("active", true));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .AsInsert(new { email = "admin@test.com", is_active = true });
        }
    }
}
