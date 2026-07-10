using DesignPattern.DDD.Aggregates.Order;
using DesignPattern.DDD.ValueObjects;

namespace DesignPattern.DDD.DomainServices
{
    /// <summary>
    /// 领域服务：跨多个实体/值对象的业务逻辑，不适合放在单个实体中。
    /// 示例：VIP 客户满减规则涉及客户等级和订单金额，不属于 Order 或 Customer 单独的职责。
    /// </summary>
    public class PricingService
    {
        public Money CalculateVipDiscount(Order order, bool isVipCustomer)
        {
            if (!isVipCustomer)
                return Money.Zero;

            var subtotal = order.Subtotal();
            // 业务规则：VIP 客户满 200 减 30
            if (subtotal.Amount >= 200)
                return new Money(30);

            return Money.Zero;
        }
    }
}
