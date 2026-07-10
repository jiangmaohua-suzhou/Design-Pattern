using System;

namespace DesignPattern.SOLID
{
    /// <summary>
    /// I - 接口隔离原则 (Interface Segregation Principle)
    /// 客户端不应被迫依赖它不使用的方法。
    /// 应将臃肿接口拆分为更小、更具体的接口。
    /// </summary>
    public static class InterfaceSegregationDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== I - 接口隔离原则 ===");

            // ✅ 打印机只需实现打印接口
            IPrinter printer = new SimplePrinter();
            printer.Print("Hello SOLID");

            // ✅ 多功能设备实现多个小接口
            IMultiFunctionDevice device = new MultiFunctionPrinter();
            device.Print("Document");
            device.Scan("photo.png");
            device.Fax("fax@company.com");
        }
    }

    // ❌ 坏例子：臃肿接口，简单打印机被迫实现不需要的方法
    public interface IBadMachine
    {
        void Print(string content);
        void Scan(string file);
        void Fax(string number);
    }

    // ✅ 好例子：接口拆分
    public interface IPrinter
    {
        void Print(string content);
    }

    public interface IScanner
    {
        void Scan(string file);
    }

    public interface IFax
    {
        void Fax(string number);
    }

    public class SimplePrinter : IPrinter
    {
        public void Print(string content)
            => Console.WriteLine($"[SimplePrinter] 打印: {content}");
    }

    public interface IMultiFunctionDevice : IPrinter, IScanner, IFax { }

    public class MultiFunctionPrinter : IMultiFunctionDevice
    {
        public void Print(string content)
            => Console.WriteLine($"[MultiFunction] 打印: {content}");

        public void Scan(string file)
            => Console.WriteLine($"[MultiFunction] 扫描: {file}");

        public void Fax(string number)
            => Console.WriteLine($"[MultiFunction] 传真至: {number}");
    }
}
