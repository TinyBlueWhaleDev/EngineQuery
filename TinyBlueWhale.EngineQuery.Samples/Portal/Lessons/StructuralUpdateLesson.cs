using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class StructuralUpdateLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("UPDATE users SET email=@email WHERE user_id=@id", ("email", "structural-updated@test.com"), ("id", 10));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("users")
                .Where("user_id", 10)
                .AsUpdate(new { email = "structural-updated@test.com" });
        }
    }
}
