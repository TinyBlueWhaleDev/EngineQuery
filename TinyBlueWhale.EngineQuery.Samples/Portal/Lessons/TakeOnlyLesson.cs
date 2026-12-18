using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class TakeOnlyLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            var page = inputs.IsSqlServer ? " OFFSET 0 ROWS FETCH NEXT @take ROWS ONLY" : " LIMIT @take";
            return new Statement("SELECT user_id AS UserId, email FROM users ORDER BY user_id" + page, ("take", 10));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .OrderBy("user_id")
                .Limit(10);
        }
    }
}
