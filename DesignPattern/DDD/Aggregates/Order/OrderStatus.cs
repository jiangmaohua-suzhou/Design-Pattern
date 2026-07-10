namespace DesignPattern.DDD.Aggregates.Order
{
    /// <summary>
    /// 订单状态。状态转换规则封装在聚合根 Order 中。
    /// </summary>
    public enum OrderStatus
    {
        Draft,      // 草稿
        Placed,     // 已下单
        Paid,       // 已付款
        Shipped,    // 已发货
        Completed,  // 已完成
        Cancelled   // 已取消
    }
}
