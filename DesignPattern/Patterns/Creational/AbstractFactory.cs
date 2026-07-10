using System;

namespace DesignPattern.Patterns.Creational
{
    /// <summary>
    /// 抽象工厂模式 (Abstract Factory)
    /// 提供一个接口，用于创建相关或依赖对象的家族，而无需指定具体类。
    /// 适用场景：需要创建一组相关对象（如 UI 主题：按钮+文本框）。
    /// </summary>
    public static class AbstractFactoryDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 抽象工厂模式 (Abstract Factory) ===");

            RenderUI(new WindowsUIFactory());
            RenderUI(new MacUIFactory());
        }

        static void RenderUI(IUIFactory factory)
        {
            var button = factory.CreateButton();
            var checkbox = factory.CreateCheckbox();
            button.Render();
            checkbox.Render();
        }
    }

    public interface IButton
    {
        void Render();
    }

    public interface ICheckbox
    {
        void Render();
    }

    public interface IUIFactory
    {
        IButton CreateButton();
        ICheckbox CreateCheckbox();
    }

    public class WindowsButton : IButton
    {
        public void Render() => Console.WriteLine("[Windows] 渲染方形按钮");
    }

    public class WindowsCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("[Windows] 渲染方形复选框");
    }

    public class MacButton : IButton
    {
        public void Render() => Console.WriteLine("[Mac] 渲染圆角按钮");
    }

    public class MacCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("[Mac] 渲染圆角复选框");
    }

    public class WindowsUIFactory : IUIFactory
    {
        public IButton CreateButton() => new WindowsButton();
        public ICheckbox CreateCheckbox() => new WindowsCheckbox();
    }

    public class MacUIFactory : IUIFactory
    {
        public IButton CreateButton() => new MacButton();
        public ICheckbox CreateCheckbox() => new MacCheckbox();
    }
}
