using System;
using DesignPattern.DDD.Aggregates.Order;
using DesignPattern.DDD.DomainEvents;
using DesignPattern.DDD.DomainServices;
using DesignPattern.DDD.Repositories;
using DesignPattern.DDD.Shared;
using DesignPattern.DDD.ValueObjects;

namespace DesignPattern.DDD.Application
{
    /// <summary>
    /// 应用服务：编排用例流程，不包含业务规则（业务规则在领域层）。
    /// 负责：开启事务、调用领域对象、发布领域事件、调用仓储。
    /// </summary>
    public class OrderApplicationService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly PricingService _pricingService;
        private readonly DomainEventDispatcher _eventDispatcher;

        public OrderApplicationService(
            IOrderRepository orderRepository,
            PricingService pricingService,
            DomainEventDispatcher eventDispatcher)
        {
            _orderRepository = orderRepository;
            _pricingService = pricingService;
            _eventDispatcher = eventDispatcher;
        }

        public Guid PlaceOrder(PlaceOrderCommand command)
        {
            var address = new Address(command.Province, command.City, command.Street, command.ZipCode);
            var order = Order.CreateDraft(command.CustomerName, address);

            foreach (var item in command.Items)
            {
                order.AddItem(
                    new ProductCode(item.ProductCode),
                    item.ProductName,
                    new Money(item.UnitPrice),
                    item.Quantity);
            }

            var discount = _pricingService.CalculateVipDiscount(order, command.IsVip);
            if (discount.Amount > 0)
                order.ApplyDiscount(discount);

            order.Place();
            _orderRepository.Save(order);
            _eventDispatcher.Dispatch(order.DomainEvents);
            order.ClearDomainEvents();

            return order.Id;
        }

        public void PayOrder(Guid orderId)
        {
            var order = _orderRepository.GetById(orderId);
            order.Pay();
            _orderRepository.Save(order);
            _eventDispatcher.Dispatch(order.DomainEvents);
            order.ClearDomainEvents();
        }

        public void ShipOrder(Guid orderId)
        {
            var order = _orderRepository.GetById(orderId);
            order.Ship();
            _orderRepository.Save(order);
            _eventDispatcher.Dispatch(order.DomainEvents);
            order.ClearDomainEvents();
        }
    }

    public class PlaceOrderCommand
    {
        public string CustomerName { get; set; }
        public string Province { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string ZipCode { get; set; }
        public bool IsVip { get; set; }
        public PlaceOrderItem[] Items { get; set; }
    }

    public class PlaceOrderItem
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

    /// <summary>
    /// 领域事件分发器（演示用）。生产环境可对接 MediatR、消息队列等。
    /// </summary>
    public class DomainEventDispatcher
    {
        public void Dispatch(System.Collections.Generic.IReadOnlyList<DomainEvent> events)
        {
            foreach (var domainEvent in events)
            {
                switch (domainEvent)
                {
                    case OrderPlacedEvent e:
                        Console.WriteLine($"  [事件] 订单已下单: {e.OrderId}, 客户={e.CustomerName}, 金额=¥{e.TotalAmount:F2}");
                        break;
                    case OrderPaidEvent e:
                        Console.WriteLine($"  [事件] 订单已付款: {e.OrderId}, 金额=¥{e.PaidAmount:F2}");
                        break;
                    case OrderShippedEvent e:
                        Console.WriteLine($"  [事件] 订单已发货: {e.OrderId}, 地址={e.ShippingAddress}");
                        break;
                }
            }
        }
    }
}
