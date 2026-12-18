using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class AttributeSelectLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT attribute_user_id,email_address,active_flag FROM attribute_users WHERE active_flag=@active ORDER BY attribute_user_id", ("active", true));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("attribute_users")
                .Select("attribute_user_id", "email_address", "active_flag")
                .Where("active_flag", true)
                .OrderBy("attribute_user_id");
        }
    }
}
