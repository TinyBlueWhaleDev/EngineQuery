using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class SameTypeGroupedSourcesLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT c.category_id AS CategoryId,p.category_id AS ParentId,COUNT(p.category_id) AS ParentCount FROM categories c LEFT JOIN categories p ON c.parent_category_id=p.category_id GROUP BY c.category_id,p.category_id HAVING COUNT(p.category_id)>=@n", ("n", 1));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("categories as c")
                .LeftJoin("categories as p", "c.parent_category_id", "p.category_id")
                .Select("c.category_id as CategoryId", "p.category_id as ParentId")
                .SelectCount("p.category_id as ParentCount")
                .GroupBy("c.category_id", "p.category_id")
                .HavingRaw("COUNT(p.category_id)>=?", 1);
        }
    }
}
