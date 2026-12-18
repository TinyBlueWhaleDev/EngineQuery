using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class DistinctLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT DISTINCT email FROM users WHERE is_active=@active ORDER BY email", ("active", true));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("email").Distinct()
                .Where("is_active", true)
                .OrderBy("email");
        }
    }
}
