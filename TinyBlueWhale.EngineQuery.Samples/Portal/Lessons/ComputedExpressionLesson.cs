using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class ComputedExpressionLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT order_id AS OrderId, total, total * @tax AS TotalWithTax, total * @tax - @discount AS FinalAmount FROM orders", ("tax", 1.16m), ("discount", 100));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .Select("order_id as OrderId", "total")
                .SelectRaw("total * ? AS TotalWithTax, total * ? - ? AS FinalAmount", 1.16m, 1.16m, 100m);
        }
    }
}
