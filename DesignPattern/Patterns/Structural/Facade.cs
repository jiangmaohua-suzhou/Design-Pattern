using System;

namespace DesignPattern.Patterns.Structural
{
    /// <summary>
    /// 外观模式 (Facade)
    /// 为子系统中的一组接口提供一个统一的高层接口，简化使用。
    /// 适用场景：复杂子系统的简化入口（如启动流程、下单流程）。
    /// </summary>
    public static class FacadeDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 外观模式 (Facade) ===");

            var homeTheater = new HomeTheaterFacade();
            homeTheater.WatchMovie("星际穿越");
            homeTheater.EndMovie();
        }
    }

    public class Projector
    {
        public void On() => Console.WriteLine("[Projector] 投影仪开启");
        public void Off() => Console.WriteLine("[Projector] 投影仪关闭");
    }

    public class SoundSystem
    {
        public void On() => Console.WriteLine("[Sound] 音响开启");
        public void SetVolume(int level) => Console.WriteLine($"[Sound] 音量设为 {level}");
        public void Off() => Console.WriteLine("[Sound] 音响关闭");
    }

    public class Screen
    {
        public void Down() => Console.WriteLine("[Screen] 幕布降下");
        public void Up() => Console.WriteLine("[Screen] 幕布升起");
    }

    public class HomeTheaterFacade
    {
        private readonly Projector _projector = new Projector();
        private readonly SoundSystem _sound = new SoundSystem();
        private readonly Screen _screen = new Screen();

        public void WatchMovie(string movie)
        {
            Console.WriteLine($"--- 开始观看: {movie} ---");
            _screen.Down();
            _projector.On();
            _sound.On();
            _sound.SetVolume(8);
        }

        public void EndMovie()
        {
            Console.WriteLine("--- 结束观影 ---");
            _sound.Off();
            _projector.Off();
            _screen.Up();
        }
    }
}
