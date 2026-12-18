using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class RootSourceLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT category_id AS CategoryId,name AS CategoryName FROM categories WHERE category_id>@id ORDER BY category_id", ("id", 0));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("categories")
                .Select("category_id as CategoryId", "name as CategoryName")
                .Where("category_id", ">", 0)
                .OrderBy("category_id");
        }
    }
}
