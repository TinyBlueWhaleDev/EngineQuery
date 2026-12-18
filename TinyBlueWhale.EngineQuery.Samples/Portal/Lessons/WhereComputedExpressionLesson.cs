using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class WhereComputedExpressionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT order_id AS OrderId, total FROM orders WHERE total * @tax > @a AND total - @fee <= @b", ("tax", 1.16m), ("a", 1000), ("fee", 50), ("b", 500));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .Select("order_id as OrderId", "total")
                .WhereRaw("total * ? > ?", 1.16m, 1000)
                .WhereRaw("total - ? <= ?", 50, 500);
        }
    }
}
