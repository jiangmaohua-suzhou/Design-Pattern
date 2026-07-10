using System;

namespace DesignPattern.SOLID
{
    /// <summary>
    /// L - 里氏替换原则 (Liskov Substitution Principle)
    /// 子类对象必须能够替换其父类对象，且程序行为不变。
    /// 子类不应破坏父类的契约（前置条件、后置条件、不变量）。
    /// </summary>
    public static class LiskovSubstitutionDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== L - 里氏替换原则 ===");

            Bird sparrow = new Sparrow();
            Bird penguin = new Penguin();

            MakeBirdFly(sparrow);  // 麻雀能飞，正常
            // MakeBirdFly(penguin); // ❌ 企鹅不能飞，违反 LSP

            // ✅ 正确设计：飞行能力单独抽象
            IFlyable eagle = new Eagle();
            eagle.Fly();
        }

        static void MakeBirdFly(Bird bird)
        {
            bird.Fly();
        }
    }

    // ❌ 坏例子：Penguin 继承 Bird 但无法飞行，违反 LSP
    public abstract class Bird
    {
        public abstract void Fly();
    }

    public class Sparrow : Bird
    {
        public override void Fly() => Console.WriteLine("[Sparrow] 麻雀在飞翔");
    }

    public class Penguin : Bird
    {
        public override void Fly()
        {
            throw new NotSupportedException("企鹅不会飞！"); // 破坏父类契约
        }
    }

    // ✅ 好例子：将"飞行"能力独立出来
    public interface IFlyable
    {
        void Fly();
    }

    public class Eagle : IFlyable
    {
        public void Fly() => Console.WriteLine("[Eagle] 老鹰在翱翔");
    }
}
