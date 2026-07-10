using System;
using System.Collections.Generic;

namespace DesignPattern.SOLID
{
    /// <summary>
    /// O - 开闭原则 (Open/Closed Principle)
    /// 软件实体应对扩展开放，对修改关闭。
    /// 新增功能时通过扩展（新类）实现，而非修改已有代码。
    /// </summary>
    public static class OpenClosedDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== O - 开闭原则 ===");

            var shapes = new List<IShape>
            {
                new Rectangle { Width = 4, Height = 5 },
                new Circle { Radius = 3 },
                new Triangle { Base = 6, Height = 4 }
            };

            var calculator = new AreaCalculator();
            Console.WriteLine($"[Good] 总面积: {calculator.TotalArea(shapes)}");
        }
    }

    public interface IShape
    {
        double Area();
    }

    public class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public double Area() => Width * Height;
    }

    public class Circle : IShape
    {
        public double Radius { get; set; }
        public double Area() => Math.PI * Radius * Radius;
    }

    // 新增图形类型只需添加新类，无需修改 AreaCalculator
    public class Triangle : IShape
    {
        public double Base { get; set; }
        public double Height { get; set; }
        public double Area() => 0.5 * Base * Height;
    }

    public class AreaCalculator
    {
        public double TotalArea(IEnumerable<IShape> shapes)
        {
            double total = 0;
            foreach (var shape in shapes)
                total += shape.Area();
            return total;
        }
    }
}
