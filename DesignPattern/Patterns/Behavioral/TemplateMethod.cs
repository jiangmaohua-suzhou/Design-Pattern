using System;

namespace DesignPattern.Patterns.Behavioral
{
    /// <summary>
    /// 模板方法模式 (Template Method)
    /// 在父类中定义算法骨架，将某些步骤延迟到子类实现。
    /// 适用场景：固定流程、可变步骤（如数据导入、报表生成）。
    /// </summary>
    public static class TemplateMethodDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 模板方法模式 (Template Method) ===");

            Beverage tea = new Tea();
            tea.PrepareRecipe();

            Console.WriteLine();

            Beverage coffee = new Coffee();
            coffee.PrepareRecipe();
        }
    }

    public abstract class Beverage
    {
        // 模板方法：定义算法骨架
        public void PrepareRecipe()
        {
            BoilWater();
            Brew();
            PourInCup();
            if (CustomerWantsCondiments())
                AddCondiments();
        }

        private void BoilWater() => Console.WriteLine("烧开水");
        private void PourInCup() => Console.WriteLine("倒入杯中");

        protected abstract void Brew();
        protected abstract void AddCondiments();

        // 钩子方法：子类可选择是否覆盖
        protected virtual bool CustomerWantsCondiments() => true;
    }

    public class Tea : Beverage
    {
        protected override void Brew() => Console.WriteLine("浸泡茶叶");
        protected override void AddCondiments() => Console.WriteLine("加入柠檬");
    }

    public class Coffee : Beverage
    {
        protected override void Brew() => Console.WriteLine("冲泡咖啡粉");
        protected override void AddCondiments() => Console.WriteLine("加入糖和牛奶");

        protected override bool CustomerWantsCondiments() => false; // 黑咖啡不加料
    }
}
