using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class InsertSelectWithSameTypeJoinLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("INSERT INTO users (email,is_active) SELECT s.email,s.is_active FROM users s LEFT JOIN users d ON s.email=d.email WHERE s.is_active=@active", ("active", true));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .AsInsert(new[] { "email", "is_active" }, new Query("users as s")
                .LeftJoin("users as d", "s.email", "d.email")
                .Select("s.email", "s.is_active")
                .Where("s.is_active", true));
        }
    }
}
