using System;
using DesignPattern.DDD.Shared;

namespace DesignPattern.DDD.DomainEvents
{
    public class OrderPlacedEvent : DomainEvent
    {
        public Guid OrderId { get; }
        public string CustomerName { get; }
        public decimal TotalAmount { get; }

        public OrderPlacedEvent(Guid orderId, string customerName, decimal totalAmount)
        {
            OrderId = orderId;
            CustomerName = customerName;
            TotalAmount = totalAmount;
        }
    }

    public class OrderPaidEvent : DomainEvent
    {
        public Guid OrderId { get; }
        public decimal PaidAmount { get; }

        public OrderPaidEvent(Guid orderId, decimal paidAmount)
        {
            OrderId = orderId;
            PaidAmount = paidAmount;
        }
    }

    public class OrderShippedEvent : DomainEvent
    {
        public Guid OrderId { get; }
        public string ShippingAddress { get; }

        public OrderShippedEvent(Guid orderId, string shippingAddress)
        {
            OrderId = orderId;
            ShippingAddress = shippingAddress;
        }
    }
}
