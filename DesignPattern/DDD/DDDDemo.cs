using System;
using DesignPattern.DDD.Application;
using DesignPattern.DDD.DomainServices;
using DesignPattern.DDD.Repositories;

namespace DesignPattern.DDD
{
    /// <summary>
    /// DDD 领域驱动设计综合演示。
    /// 以「订单」限界上下文为例，展示战术设计的核心构建块。
    /// </summary>
    public static class DDDDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== DDD 领域驱动设计 ===");

            // 组装依赖（生产环境使用 DI 容器）
            var repository = new InMemoryOrderRepository();
            var pricingService = new PricingService();
            var eventDispatcher = new DomainEventDispatcher();
            var orderService = new OrderApplicationService(repository, pricingService, eventDispatcher);

            // 用例 1：VIP 客户下单（触发满减领域服务）
            Console.WriteLine("\n── 用例 1: VIP 客户下单 ──");
            var orderId = orderService.PlaceOrder(new PlaceOrderCommand
            {
                CustomerName = "张三",
                Province = "广东省",
                City = "深圳市",
                Street = "南山区科技园路 1 号",
                ZipCode = "518000",
                IsVip = true,
                Items = new[]
                {
                    new PlaceOrderItem { ProductCode = "PH-1001", ProductName = "机械键盘", UnitPrice = 129, Quantity = 1 },
                    new PlaceOrderItem { ProductCode = "PH-1002", ProductName = "无线鼠标", UnitPrice = 89, Quantity = 1 }
                }
            });
            Console.WriteLine($"  订单 ID: {orderId}");

            // 用例 2：付款 → 发货（状态流转 + 领域事件）
            Console.WriteLine("\n── 用例 2: 付款并发货 ──");
            orderService.PayOrder(orderId);
            orderService.ShipOrder(orderId);

            // 用例 3：演示聚合不变量保护
            Console.WriteLine("\n── 用例 3: 聚合不变量（非法操作被拦截）──");
            try
            {
                var order = repository.GetById(orderId);
                order.AddItem(new ValueObjects.ProductCode("PH-1003"), "耳机", new ValueObjects.Money(199), 1);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  [拦截] {ex.Message}");
            }

            try
            {
                orderService.ShipOrder(orderId); // 已发货，不能再次发货
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  [拦截] {ex.Message}");
            }

            // 用例 4：值对象校验
            Console.WriteLine("\n── 用例 4: 值对象校验 ──");
            try
            {
                new ValueObjects.ProductCode("invalid-code");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  [拦截] {ex.Message}");
            }

            DemonstrateBoundedContext();
        }

        /// <summary>
        /// 战略设计：限界上下文概念演示（纯概念，无运行时代码）。
        /// </summary>
        static void DemonstrateBoundedContext()
        {
            Console.WriteLine("\n── 战略设计: 限界上下文 ──");
            Console.WriteLine("  销售上下文 (Sales)    : Order, Customer, Product  — 关注下单与定价");
            Console.WriteLine("  物流上下文 (Shipping) : Shipment, Carrier, Route   — 关注发货与配送");
            Console.WriteLine("  库存上下文 (Inventory): Stock, Warehouse, Reserve  — 关注库存扣减");
            Console.WriteLine("  → 同一词「Order」在不同上下文中有不同含义，通过上下文映射协作");
        }
    }
}
