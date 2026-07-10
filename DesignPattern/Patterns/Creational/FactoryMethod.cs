using System;

namespace DesignPattern.Patterns.Creational
{
    /// <summary>
    /// 工厂方法模式 (Factory Method)
    /// 定义创建对象的接口，由子类决定实例化哪个类。
    /// 适用场景：创建逻辑复杂、需要根据条件创建不同产品时。
    /// </summary>
    public static class FactoryMethodDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 工厂方法模式 (Factory Method) ===");

            ILoggerFactory consoleFactory = new ConsoleLoggerFactory();
            ILoggerFactory fileFactory = new FileLoggerFactory();

            var consoleLogger = consoleFactory.CreateLogger();
            var fileLogger = fileFactory.CreateLogger();

            consoleLogger.Log("应用启动");
            fileLogger.Log("写入日志文件");
        }
    }

    public interface ILogger
    {
        void Log(string message);
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
            => Console.WriteLine($"[ConsoleLogger] {message}");
    }

    public class FileLogger : ILogger
    {
        public void Log(string message)
            => Console.WriteLine($"[FileLogger] {message}");
    }

    public interface ILoggerFactory
    {
        ILogger CreateLogger();
    }

    public class ConsoleLoggerFactory : ILoggerFactory
    {
        public ILogger CreateLogger() => new ConsoleLogger();
    }

    public class FileLoggerFactory : ILoggerFactory
    {
        public ILogger CreateLogger() => new FileLogger();
    }
}
