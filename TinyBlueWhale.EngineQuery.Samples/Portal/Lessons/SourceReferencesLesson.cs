using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class SourceReferencesLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT c.category_id AS CategoryId,c.name AS CategoryName,p.category_id AS ParentId,p.name AS ParentName FROM categories c LEFT JOIN categories p ON c.parent_category_id=p.category_id WHERE c.category_id>@zero ORDER BY p.category_id", ("zero", 0));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("categories as c")
                .LeftJoin("categories as p", "c.parent_category_id", "p.category_id")
                .Select("c.category_id as CategoryId", "c.name as CategoryName", "p.category_id as ParentId", "p.name as ParentName")
                .Where("c.category_id", ">", 0)
                .OrderBy("p.category_id");
        }
    }
}
