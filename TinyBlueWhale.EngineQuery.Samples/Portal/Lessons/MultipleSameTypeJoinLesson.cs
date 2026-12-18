using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class MultipleSameTypeJoinLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT c.category_id AS CategoryId,c.name AS CategoryName,p.category_id,p1.category_id,p2.category_id FROM categories c LEFT JOIN categories p ON c.parent_category_id=p.category_id LEFT JOIN categories p1 ON c.parent_category_id=p1.category_id LEFT JOIN categories p2 ON c.parent_category_id=p2.category_id ORDER BY c.category_id");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("categories as c")
                .LeftJoin("categories as p", "c.parent_category_id", "p.category_id")
                .LeftJoin("categories as p1", "c.parent_category_id", "p1.category_id")
                .LeftJoin("categories as p2", "c.parent_category_id", "p2.category_id")
                .Select("c.category_id as CategoryId", "c.name as CategoryName", "p.category_id", "p1.category_id", "p2.category_id")
                .OrderBy("c.category_id");
        }
    }
}
