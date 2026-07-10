using System;

namespace DesignPattern.Patterns.Structural
{
    /// <summary>
    /// 装饰器模式 (Decorator)
    /// 动态地给对象添加额外的职责，比继承更灵活。
    /// 适用场景：日志、缓存、权限校验等横切关注点的叠加。
    /// </summary>
    public static class DecoratorDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 装饰器模式 (Decorator) ===");

            ICoffee coffee = new SimpleCoffee();
            Console.WriteLine($"{coffee.Description()} - ¥{coffee.Cost()}");

            coffee = new MilkDecorator(coffee);
            coffee = new SugarDecorator(coffee);
            Console.WriteLine($"{coffee.Description()} - ¥{coffee.Cost()}");
        }
    }

    public interface ICoffee
    {
        string Description();
        decimal Cost();
    }

    public class SimpleCoffee : ICoffee
    {
        public string Description() => "黑咖啡";
        public decimal Cost() => 15m;
    }

    public abstract class CoffeeDecorator : ICoffee
    {
        protected readonly ICoffee _coffee;

        protected CoffeeDecorator(ICoffee coffee) => _coffee = coffee;

        public virtual string Description() => _coffee.Description();
        public virtual decimal Cost() => _coffee.Cost();
    }

    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override string Description() => _coffee.Description() + " + 牛奶";
        public override decimal Cost() => _coffee.Cost() + 3m;
    }

    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }

        public override string Description() => _coffee.Description() + " + 糖";
        public override decimal Cost() => _coffee.Cost() + 1m;
    }
}
