using System;
using System.Collections.Generic;
using System.Linq;
using DesignPattern.DDD.DomainEvents;
using DesignPattern.DDD.Shared;
using DesignPattern.DDD.ValueObjects;

namespace DesignPattern.DDD.Aggregates.Order
{
    /// <summary>
    /// 聚合根：订单。外部只能通过聚合根访问聚合内的对象，保证业务不变量。
    /// </summary>
    public class Order : Entity<Guid>, IAggregateRoot
    {
        private readonly List<OrderItem> _items = new List<OrderItem>();
        private readonly List<DomainEvent> _domainEvents = new List<DomainEvent>();

        public string CustomerName { get; private set; }
        public Address ShippingAddress { get; private set; }
        public OrderStatus Status { get; private set; }
        public Money Discount { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
        public IReadOnlyList<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        private Order(Guid id, string customerName, Address shippingAddress)
            : base(id)
        {
            CustomerName = customerName;
            ShippingAddress = shippingAddress;
            Status = OrderStatus.Draft;
            Discount = Money.Zero;
            CreatedAt = DateTime.Now;
        }

        /// <summary>
        /// 工厂方法：创建草稿订单。
        /// </summary>
        public static Order CreateDraft(string customerName, Address shippingAddress)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("客户姓名不能为空");

            return new Order(Guid.NewGuid(), customerName, shippingAddress);
        }

        public void AddItem(ProductCode productCode, string productName, Money unitPrice, int quantity)
        {
            EnsureDraft();
            _items.Add(new OrderItem(Guid.NewGuid(), productCode, productName, unitPrice, quantity));
        }

        public void ApplyDiscount(Money discount)
        {
            EnsureDraft();
            if (discount.Amount > Subtotal().Amount)
                throw new InvalidOperationException("折扣不能超过订单总额");
            Discount = discount;
        }

        public Money Subtotal()
        {
            return _items.Aggregate(Money.Zero, (sum, item) => sum.Add(item.Subtotal()));
        }

        public Money TotalAmount()
        {
            return Subtotal().Subtract(Discount);
        }

        public void Place()
        {
            EnsureDraft();
            if (_items.Count == 0)
                throw new InvalidOperationException("订单至少包含一个商品");

            Status = OrderStatus.Placed;
            AddDomainEvent(new OrderPlacedEvent(Id, CustomerName, TotalAmount().Amount));
        }

        public void Pay()
        {
            if (Status != OrderStatus.Placed)
                throw new InvalidOperationException("只有已下单的订单才能付款");

            Status = OrderStatus.Paid;
            AddDomainEvent(new OrderPaidEvent(Id, TotalAmount().Amount));
        }

        public void Ship()
        {
            if (Status != OrderStatus.Paid)
                throw new InvalidOperationException("只有已付款的订单才能发货");

            Status = OrderStatus.Shipped;
            AddDomainEvent(new OrderShippedEvent(Id, ShippingAddress.ToString()));
        }

        public void Complete()
        {
            if (Status != OrderStatus.Shipped)
                throw new InvalidOperationException("只有已发货的订单才能完成");

            Status = OrderStatus.Completed;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Shipped || Status == OrderStatus.Completed)
                throw new InvalidOperationException("已发货或已完成的订单不能取消");

            Status = OrderStatus.Cancelled;
        }

        public void ClearDomainEvents() => _domainEvents.Clear();

        private void EnsureDraft()
        {
            if (Status != OrderStatus.Draft)
                throw new InvalidOperationException("只有草稿状态的订单才能修改");
        }

        private void AddDomainEvent(DomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    }
}
