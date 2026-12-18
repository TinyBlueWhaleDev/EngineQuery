using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class InsertSelectWithWhereLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("INSERT INTO users (email,is_active) SELECT s.email,s.is_active FROM users s WHERE s.is_active=@active", ("active", true));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .AsInsert(new[] { "email", "is_active" }, new Query("users as s")
                .Select("s.email", "s.is_active")
                .Where("s.is_active", true));
        }
    }
}
