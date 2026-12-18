using Query = SqlKata.Query;

namespace TinyBlueWhale.EngineQuery.Samples.Portal.Lessons
{
    internal static class CaseWhenLesson
    {
        internal static Statement BuildRawSql(Inputs inputs)
        {
            return new Statement("SELECT order_id AS OrderId, total, CASE WHEN total > @low AND total < @high THEN @vip ELSE @standard END AS CustomerType, CASE WHEN total <= @zero THEN @invalid ELSE @valid END AS OrderStatus FROM orders", ("low", 1000), ("high", 5000), ("vip", "VIP"), ("standard", "STANDARD"), ("zero", 0), ("invalid", "INVALID"), ("valid", "VALID"));
        }

        internal static Query BuildSqlKataQuery(Inputs inputs)
        {
            return new Query("orders")
                .Select("order_id as OrderId", "total")
                .SelectRaw("CASE WHEN total > ? AND total < ? THEN ? ELSE ? END AS CustomerType", 1000, 5000, "VIP", "STANDARD")
                .SelectRaw("CASE WHEN total <= ? THEN ? ELSE ? END AS OrderStatus", 0, "INVALID", "VALID");
        }
    }
}
