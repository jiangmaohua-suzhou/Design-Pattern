using System;

namespace DesignPattern.SOLID
{
    /// <summary>
    /// D - 依赖倒置原则 (Dependency Inversion Principle)
    /// 高层模块不应依赖低层模块，二者都应依赖抽象。
    /// 抽象不应依赖细节，细节应依赖抽象。
    /// </summary>
    public static class DependencyInversionDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== D - 依赖倒置原则 ===");

            // ❌ 坏例子：OrderService 直接依赖 MySqlDatabase
            var badService = new BadOrderService();
            badService.CreateOrder("ORD-001");

            // ✅ 好例子：依赖抽象接口，可轻松切换数据库
            IMessageSender emailSender = new EmailSender();
            IMessageSender smsSender = new SmsSender();

            var goodService = new GoodNotificationService(emailSender);
            goodService.Send("您的订单已发货");

            goodService = new GoodNotificationService(smsSender);
            goodService.Send("验证码: 123456");
        }
    }

    // ❌ 坏例子：高层直接依赖具体实现
    public class MySqlDatabase
    {
        public void Save(string data) => Console.WriteLine($"[MySQL] 保存: {data}");
    }

    public class BadOrderService
    {
        private readonly MySqlDatabase _db = new MySqlDatabase(); // 紧耦合

        public void CreateOrder(string orderId)
        {
            _db.Save(orderId);
        }
    }

    // ✅ 好例子：依赖抽象
    public interface IMessageSender
    {
        void Send(string message);
    }

    public class EmailSender : IMessageSender
    {
        public void Send(string message)
            => Console.WriteLine($"[Email] {message}");
    }

    public class SmsSender : IMessageSender
    {
        public void Send(string message)
            => Console.WriteLine($"[SMS] {message}");
    }

    public class GoodNotificationService
    {
        private readonly IMessageSender _sender;

        public GoodNotificationService(IMessageSender sender)
        {
            _sender = sender;
        }

        public void Send(string message) => _sender.Send(message);
    }
}
