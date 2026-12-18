using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class FluentDeleteLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("DELETE FROM users WHERE user_id=@id", ("id", 10));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Where("user_id", 10)
                .AsDelete();
        }
    }
}
