using System;
using System.IO;

namespace DesignPattern.SOLID
{
    /// <summary>
    /// S - 单一职责原则 (Single Responsibility Principle)
    /// 一个类应该只有一个引起它变化的原因，即只负责一项职责。
    /// </summary>
    public static class SingleResponsibilityDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== S - 单一职责原则 ===");

            // ❌ 违反 SRP：UserService 同时负责用户逻辑和文件持久化
            var badService = new BadUserService();
            badService.Register("Alice", "alice@example.com");

            // ✅ 遵循 SRP：职责分离
            var repository = new UserFileRepository();
            var goodService = new GoodUserService(repository);
            goodService.Register("Bob", "bob@example.com");
        }
    }

    // ❌ 坏例子：一个类承担了注册逻辑 + 文件读写
    public class BadUserService
    {
        public void Register(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("姓名不能为空");

            var user = $"{name},{email}";
            File.WriteAllText("users_bad.txt", user); // 持久化逻辑混在业务类中
            Console.WriteLine($"[Bad] 用户已注册: {name}");
        }
    }

    // ✅ 好例子：持久化职责独立
    public interface IUserRepository
    {
        void Save(string name, string email);
    }

    public class UserFileRepository : IUserRepository
    {
        public void Save(string name, string email)
        {
            File.WriteAllText("users_good.txt", $"{name},{email}");
        }
    }

    public class GoodUserService
    {
        private readonly IUserRepository _repository;

        public GoodUserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public void Register(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("姓名不能为空");

            _repository.Save(name, email);
            Console.WriteLine($"[Good] 用户已注册: {name}");
        }
    }
}
