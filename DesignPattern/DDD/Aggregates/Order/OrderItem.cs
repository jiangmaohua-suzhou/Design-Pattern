using System;
using DesignPattern.DDD.Shared;
using DesignPattern.DDD.ValueObjects;

namespace DesignPattern.DDD.Aggregates.Order
{
    /// <summary>
    /// 实体（聚合内）：订单项。只能通过聚合根 Order 访问和修改。
    /// </summary>
    public class OrderItem : Entity<Guid>
    {
        public ProductCode ProductCode { get; private set; }
        public string ProductName { get; private set; }
        public Money UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        internal OrderItem(Guid id, ProductCode productCode, string productName, Money unitPrice, int quantity)
            : base(id)
        {
            if (quantity <= 0)
                throw new ArgumentException("数量必须大于 0");

            ProductCode = productCode;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public Money Subtotal() => UnitPrice.Multiply(Quantity);
    }
}
