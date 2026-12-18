using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class SkipAndTakeLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            var page = inputs.IsSqlServer ? " OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY" : " LIMIT @take OFFSET @skip";
            return new Statement("SELECT user_id AS UserId, email FROM users ORDER BY user_id" + page, ("skip", 20), ("take", 10));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Select("user_id as UserId", "email")
                .OrderBy("user_id")
                .Offset(20)
                .Limit(10);
        }
    }
}
