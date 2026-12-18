using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class CollectionUpdateLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("UPDATE users SET is_active=@active WHERE user_id IN @ids", ("active", false), ("ids", new[] { 10, 20, 30 }));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .WhereIn("user_id", new[] { 10, 20, 30 })
                .AsUpdate(new { is_active = false });
        }
    }
}
