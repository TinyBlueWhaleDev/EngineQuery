using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class LogicalExpressionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT order_id AS OrderId, total FROM orders WHERE (total > @a AND total < @b) AND (total < @c OR total > @d)", ("a", 1000), ("b", 5000), ("c", 100), ("d", 10000));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .Select("order_id as OrderId", "total")
                .Where("total", ">", 1000)
                .Where("total", "<", 5000)
                .Where(s => s
                .Where("total", "<", 100)
                .OrWhere("total", ">", 10000));
        }
    }
}
