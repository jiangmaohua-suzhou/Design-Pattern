using System;

namespace DesignPattern.Patterns.Behavioral
{
    /// <summary>
    /// 策略模式 (Strategy)
    /// 定义一系列算法，把它们封装起来，并使它们可以互相替换。
    /// 适用场景：支付方式、排序算法、折扣计算等可切换的行为。
    /// </summary>
    public static class StrategyDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 策略模式 (Strategy) ===");

            var cart = new ShoppingCart();

            cart.SetPaymentStrategy(new CreditCardPayment("6222-****-1234"));
            cart.Checkout(299.00m);

            cart.SetPaymentStrategy(new WeChatPayment());
            cart.Checkout(59.90m);
        }
    }

    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }

    public class CreditCardPayment : IPaymentStrategy
    {
        private readonly string _cardNumber;
        public CreditCardPayment(string cardNumber) => _cardNumber = cardNumber;

        public void Pay(decimal amount)
            => Console.WriteLine($"[信用卡] 卡号 {_cardNumber} 支付 ¥{amount}");
    }

    public class WeChatPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
            => Console.WriteLine($"[微信] 扫码支付 ¥{amount}");
    }

    public class ShoppingCart
    {
        private IPaymentStrategy _paymentStrategy;

        public void SetPaymentStrategy(IPaymentStrategy strategy)
            => _paymentStrategy = strategy;

        public void Checkout(decimal amount)
            => _paymentStrategy.Pay(amount);
    }
}
