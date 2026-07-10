using System;

namespace DesignPattern.Patterns.Creational
{
    /// <summary>
    /// 单例模式 (Singleton)
    /// 确保一个类只有一个实例，并提供全局访问点。
    /// 适用场景：配置管理、日志、数据库连接池、线程池等。
    /// </summary>
    public sealed class SingletonDemo
    {
        private static readonly Lazy<SingletonDemo> _instance =
            new Lazy<SingletonDemo>(() => new SingletonDemo());

        private SingletonDemo() { }

        public static SingletonDemo Instance => _instance.Value;

        public void DoWork()
            => Console.WriteLine($"[Singleton] 实例 HashCode: {GetHashCode()}");

        public static void Run()
        {
            Console.WriteLine("\n=== 单例模式 (Singleton) ===");
            var s1 = SingletonDemo.Instance;
            var s2 = SingletonDemo.Instance;
            s1.DoWork();
            s2.DoWork();
            Console.WriteLine($"同一实例: {ReferenceEquals(s1, s2)}");
        }
    }
}
