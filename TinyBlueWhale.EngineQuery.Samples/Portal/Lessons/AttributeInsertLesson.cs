using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class AttributeInsertLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("INSERT INTO attribute_users (email_address,active_flag) VALUES (@email,@active)", ("email", "attribute@test.com"), ("active", true));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("attribute_users")
                .AsInsert(new { email_address = "attribute@test.com", active_flag = true });
        }
    }
}
