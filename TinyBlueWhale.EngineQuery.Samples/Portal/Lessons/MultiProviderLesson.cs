using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class MultiProviderLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT log_id AS LogId,message_text AS Message,created_at AS CreatedAt,is_active AS IsActive FROM system_logs WHERE is_active=@active AND message_text LIKE @pattern ORDER BY created_at DESC", ("active", true), ("pattern", "%error%"));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("system_logs")
                .Select("log_id as LogId", "message_text as Message", "created_at as CreatedAt", "is_active as IsActive")
                .Where("is_active", true)
                .Where("message_text", "like", "%error%")
                .OrderByDesc("created_at");
        }
    }
}
