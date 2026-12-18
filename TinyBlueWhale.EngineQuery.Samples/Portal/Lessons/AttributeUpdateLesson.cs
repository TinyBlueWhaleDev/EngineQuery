using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class AttributeUpdateLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("UPDATE attribute_users SET email_address=@email WHERE attribute_user_id=@id", ("email", "updated-attribute@test.com"), ("id", 25));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("attribute_users")
                .Where("attribute_user_id", 25)
                .AsUpdate(new { email_address = "updated-attribute@test.com" });
        }
    }
}
