using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class DynamicOrderingPaginationLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            var page = inputs.IsSqlServer ? " OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY" : " LIMIT @take OFFSET @skip";
            const string sortBy = "EMAIL";
            const bool descending = true;
            var key = sortBy == "EMAIL" ? "email" : "user_id";
            var direction = descending ? "DESC" : "ASC";
            return new Statement($"SELECT user_id AS UserId, email FROM users ORDER BY {key} {direction},user_id" + page, ("skip", 20), ("take", 10));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            const string sortBy = "EMAIL";
            const bool descending = true;
            var key = sortBy == "EMAIL" ? "email" : "user_id";
            var q = new Query("users")
                .Select("user_id as UserId", "email");
            return (descending ? q
                .OrderByDesc(key) : q
                .OrderBy(key))
                .OrderBy("user_id")
                .Offset(20)
                .Limit(10);
        }
    }
}
