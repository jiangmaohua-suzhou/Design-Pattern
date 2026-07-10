using System;
using System.Collections.Generic;

namespace DesignPattern.Patterns.Behavioral
{
    /// <summary>
    /// 观察者模式 (Observer)
    /// 定义对象间一对多的依赖关系，当一个对象状态改变时，所有依赖者都会收到通知。
    /// 适用场景：事件系统、消息推送、MVC 中的模型-视图绑定。
    /// </summary>
    public static class ObserverDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 观察者模式 (Observer) ===");

            var stock = new Stock("AAPL", 150.00m);
            var emailObserver = new EmailAlert("user@example.com");
            var smsObserver = new SmsAlert("138****8888");

            stock.Attach(emailObserver);
            stock.Attach(smsObserver);

            stock.SetPrice(155.00m);
            stock.SetPrice(148.00m);

            stock.Detach(smsObserver);
            stock.SetPrice(160.00m);
        }
    }

    public interface IObserver
    {
        void Update(string symbol, decimal newPrice);
    }

    public class Stock
    {
        private readonly List<IObserver> _observers = new List<IObserver>();
        public string Symbol { get; }
        public decimal Price { get; private set; }

        public Stock(string symbol, decimal price)
        {
            Symbol = symbol;
            Price = price;
        }

        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);

        public void SetPrice(decimal newPrice)
        {
            Price = newPrice;
            Notify();
        }

        private void Notify()
        {
            foreach (var observer in _observers)
                observer.Update(Symbol, Price);
        }
    }

    public class EmailAlert : IObserver
    {
        private readonly string _email;
        public EmailAlert(string email) => _email = email;

        public void Update(string symbol, decimal newPrice)
            => Console.WriteLine($"[Email → {_email}] {symbol} 价格更新为 ¥{newPrice}");
    }

    public class SmsAlert : IObserver
    {
        private readonly string _phone;
        public SmsAlert(string phone) => _phone = phone;

        public void Update(string symbol, decimal newPrice)
            => Console.WriteLine($"[SMS → {_phone}] {symbol} 价格更新为 ¥{newPrice}");
    }
}
