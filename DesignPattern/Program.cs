using System;
using DesignPattern.DDD;
using DesignPattern.Patterns.Behavioral;
using DesignPattern.Patterns.Creational;
using DesignPattern.Patterns.Structural;
using DesignPattern.SOLID;

namespace DesignPattern
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("╔══════════════════════════════════════════╗");
      Console.WriteLine("║  SOLID · 设计模式 · DDD 领域驱动设计     ║");
      Console.WriteLine("╚══════════════════════════════════════════╝");

      // ── SOLID 原则 ──
      SingleResponsibilityDemo.Run();
      OpenClosedDemo.Run();
      LiskovSubstitutionDemo.Run();
      InterfaceSegregationDemo.Run();
      DependencyInversionDemo.Run();

      // ── 创建型模式 ──
      SingletonDemo.Run();
      FactoryMethodDemo.Run();
      AbstractFactoryDemo.Run();
      BuilderDemo.Run();

      // ── 结构型模式 ──
      AdapterDemo.Run();
      DecoratorDemo.Run();
      FacadeDemo.Run();
      ProxyDemo.Run();

      // ── 行为型模式 ──
      StrategyDemo.Run();
      ObserverDemo.Run();
      CommandDemo.Run();
      TemplateMethodDemo.Run();
      StateDemo.Run();

      // ── DDD 领域驱动设计 ──
      DDDDemo.Run();

      Console.WriteLine("\n按任意键退出...");
      Console.ReadKey();
    }
  }
}
