using System;

namespace DesignPattern.Patterns.Structural
{
    /// <summary>
    /// 代理模式 (Proxy)
    /// 为其他对象提供一种代理以控制对这个对象的访问。
    /// 适用场景：懒加载、访问控制、缓存、远程代理。
    /// </summary>
    public static class ProxyDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 代理模式 (Proxy) ===");

            IImage image = new ImageProxy("photo.jpg");
            Console.WriteLine("代理已创建，图片尚未加载");
            image.Display(); // 首次访问时才真正加载
            image.Display(); // 第二次直接使用缓存
        }
    }

    public interface IImage
    {
        void Display();
    }

    public class RealImage : IImage
    {
        private readonly string _filename;

        public RealImage(string filename)
        {
            _filename = filename;
            LoadFromDisk();
        }

        private void LoadFromDisk()
            => Console.WriteLine($"[RealImage] 从磁盘加载: {_filename}");

        public void Display()
            => Console.WriteLine($"[RealImage] 显示: {_filename}");
    }

    public class ImageProxy : IImage
    {
        private readonly string _filename;
        private RealImage _realImage;

        public ImageProxy(string filename) => _filename = filename;

        public void Display()
        {
            if (_realImage == null)
                _realImage = new RealImage(_filename); // 懒加载
            else
                Console.WriteLine("[Proxy] 使用缓存的图片");
            _realImage.Display();
        }
    }
}
