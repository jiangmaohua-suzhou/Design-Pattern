using System;
using System.Text;

namespace DesignPattern.Patterns.Creational
{
    /// <summary>
    /// 建造者模式 (Builder)
    /// 将复杂对象的构建与表示分离，使同样的构建过程可以创建不同的表示。
    /// 适用场景：对象有很多可选参数、构建步骤复杂（如 SQL 构建、HTTP 请求构建）。
    /// </summary>
    public static class BuilderDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 建造者模式 (Builder) ===");

            var pizza = new PizzaBuilder()
                .SetSize("大")
                .AddTopping("芝士")
                .AddTopping("培根")
                .SetCrust("薄脆")
                .Build();

            Console.WriteLine(pizza);
        }
    }

    public class Pizza
    {
        public string Size { get; set; }
        public string Crust { get; set; }
        public string Toppings { get; set; }

        public override string ToString()
            => $"[Pizza] 尺寸:{Size}, 饼底:{Crust}, 配料:{Toppings}";
    }

    public class PizzaBuilder
    {
        private readonly Pizza _pizza = new Pizza();
        private readonly StringBuilder _toppings = new StringBuilder();

        public PizzaBuilder SetSize(string size)
        {
            _pizza.Size = size;
            return this;
        }

        public PizzaBuilder SetCrust(string crust)
        {
            _pizza.Crust = crust;
            return this;
        }

        public PizzaBuilder AddTopping(string topping)
        {
            if (_toppings.Length > 0) _toppings.Append(", ");
            _toppings.Append(topping);
            return this;
        }

        public Pizza Build()
        {
            _pizza.Toppings = _toppings.ToString();
            return _pizza;
        }
    }
}
