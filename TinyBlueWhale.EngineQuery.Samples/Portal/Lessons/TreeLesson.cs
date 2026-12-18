using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class TreeLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            var prefix = inputs.IsSqlServer ? "WITH" : "WITH RECURSIVE";
            return new Statement($"{prefix} category_tree AS (SELECT category_id, parent_category_id, name FROM categories WHERE parent_category_id IS NULL UNION ALL SELECT c.category_id,c.parent_category_id,c.name FROM categories c JOIN category_tree t ON t.category_id=c.parent_category_id) SELECT category_id AS Id,parent_category_id AS ParentId,name AS Name FROM category_tree");
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("category_tree")
                .WithRaw("category_tree", "SELECT category_id,parent_category_id,name FROM categories WHERE parent_category_id IS NULL UNION ALL SELECT c.category_id,c.parent_category_id,c.name FROM categories c JOIN category_tree t ON c.parent_category_id=t.category_id")
                .Select("category_id as Id", "parent_category_id as ParentId", "name as Name");
        }
    }
}
