using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class AttributeDeleteLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("DELETE FROM attribute_users WHERE attribute_user_id=@id", ("id", 25));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("attribute_users")
                .Where("attribute_user_id", 25)
                .AsDelete();
        }
    }
}
