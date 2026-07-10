# SOLID 原则 & 常用设计模式 学习指南

> C# (.NET Framework 4.7.2) 可运行示例项目，涵盖 SOLID 五大原则与 13 种常用设计模式。

---

## 目录

- [快速开始](#快速开始)
- [项目结构](#项目结构)
- [一、SOLID 原则](#一solid-原则)
  - [S - 单一职责原则](#s---单一职责原则-single-responsibility-principle)
  - [O - 开闭原则](#o---开闭原则-openclosed-principle)
  - [L - 里氏替换原则](#l---里氏替换原则-liskov-substitution-principle)
  - [I - 接口隔离原则](#i---接口隔离原则-interface-segregation-principle)
  - [D - 依赖倒置原则](#d---依赖倒置原则-dependency-inversion-principle)
- [二、设计模式](#二设计模式)
  - [创建型模式](#创建型模式)
  - [结构型模式](#结构型模式)
  - [行为型模式](#行为型模式)
- [三、SOLID 与设计模式的关系](#三solid-与设计模式的关系)
- [四、学习建议](#四学习建议)

---

## 快速开始

### 运行方式

```bash
# 方式一：Visual Studio 打开 DesignPattern.sln，按 F5 运行

# 方式二：命令行编译并运行
msbuild DesignPattern\DesignPattern.csproj /p:Configuration=Debug
DesignPattern\bin\Debug\DesignPattern.exe
```

### 技术栈

| 项目 | 说明 |
|------|------|
| 语言 | C# |
| 框架 | .NET Framework 4.7.2 |
| 类型 | 控制台应用程序 |

---

## 项目结构

```
DesignPattern/
├── DesignPattern.sln
└── DesignPattern/
    ├── Program.cs                          # 统一演示入口
    ├── SOLID/
    │   ├── S_SingleResponsibility.cs       # 单一职责原则
    │   ├── O_OpenClosed.cs                 # 开闭原则
    │   ├── L_LiskovSubstitution.cs         # 里氏替换原则
    │   ├── I_InterfaceSegregation.cs       # 接口隔离原则
    │   └── D_DependencyInversion.cs        # 依赖倒置原则
    └── Patterns/
        ├── Creational/                     # 创建型模式
        │   ├── Singleton.cs
        │   ├── FactoryMethod.cs
        │   ├── AbstractFactory.cs
        │   └── Builder.cs
        ├── Structural/                     # 结构型模式
        │   ├── Adapter.cs
        │   ├── Decorator.cs
        │   ├── Facade.cs
        │   └── Proxy.cs
        └── Behavioral/                     # 行为型模式
            ├── Strategy.cs
            ├── Observer.cs
            ├── Command.cs
            ├── TemplateMethod.cs
            └── State.cs
```

---

## 一、SOLID 原则

SOLID 是面向对象设计的五个核心原则，由 Robert C. Martin（Uncle Bob）提出。它们帮助开发者构建**可维护、可扩展、可测试**的软件系统。

```
S → Single Responsibility    单一职责
O → Open/Closed              开闭原则
L → Liskov Substitution      里氏替换
I → Interface Segregation    接口隔离
D → Dependency Inversion     依赖倒置
```

---

### S - 单一职责原则 (Single Responsibility Principle)

> **一个类应该只有一个引起它变化的原因。**

#### 核心思想

每个类只负责一项职责。当需求变化时，只需修改对应的类，不会影响其他无关功能。

#### 违反示例 vs 正确示例

| 违反 SRP | 遵循 SRP |
|----------|----------|
| `BadUserService` 同时负责注册逻辑和文件持久化 | `GoodUserService` 只管注册，`UserFileRepository` 只管存储 |
| 修改存储方式需要改业务类 | 职责分离，各自独立演化 |

#### 代码示例

**❌ 坏例子：职责混杂**

```csharp
public class BadUserService
{
    public void Register(string name, string email)
    {
        // 业务校验
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("姓名不能为空");

        // 持久化逻辑混在业务类中
        File.WriteAllText("users_bad.txt", $"{name},{email}");
    }
}
```

**✅ 好例子：职责分离**

```csharp
public interface IUserRepository
{
    void Save(string name, string email);
}

public class UserFileRepository : IUserRepository
{
    public void Save(string name, string email)
        => File.WriteAllText("users_good.txt", $"{name},{email}");
}

public class GoodUserService
{
    private readonly IUserRepository _repository;

    public GoodUserService(IUserRepository repository)
        => _repository = repository;

    public void Register(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("姓名不能为空");

        _repository.Save(name, email);
    }
}
```

📁 源码：`DesignPattern/SOLID/S_SingleResponsibility.cs`

---

### O - 开闭原则 (Open/Closed Principle)

> **软件实体应对扩展开放，对修改关闭。**

#### 核心思想

新增功能时，通过**添加新类**来扩展，而不是修改已有代码。降低引入 Bug 的风险。

#### 代码示例

```csharp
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

// 新增图形类型：只需添加新类，无需修改 AreaCalculator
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
```

📁 源码：`DesignPattern/SOLID/O_OpenClosed.cs`

---

### L - 里氏替换原则 (Liskov Substitution Principle)

> **子类对象必须能够替换其父类对象，且程序行为不变。**

#### 核心思想

子类不应破坏父类的契约（前置条件、后置条件、不变量）。如果子类不能完全替代父类，说明继承关系设计有问题。

#### 经典反例：企鹅与鸟

```csharp
// ❌ 企鹅继承鸟，但 Fly() 抛异常 — 违反 LSP
public abstract class Bird
{
    public abstract void Fly();
}

public class Penguin : Bird
{
    public override void Fly()
        => throw new NotSupportedException("企鹅不会飞！");
}
```

#### 正确设计：能力独立抽象

```csharp
// ✅ 飞行能力单独抽象，只有能飞的鸟才实现
public interface IFlyable
{
    void Fly();
}

public class Eagle : IFlyable
{
    public void Fly() => Console.WriteLine("老鹰在翱翔");
}
```

📁 源码：`DesignPattern/SOLID/L_LiskovSubstitution.cs`

---

### I - 接口隔离原则 (Interface Segregation Principle)

> **客户端不应被迫依赖它不使用的方法。**

#### 核心思想

将臃肿的大接口拆分为多个小而专一的接口，让实现类只实现自己需要的部分。

#### 代码示例

```csharp
// ❌ 臃肿接口：简单打印机被迫实现 Scan、Fax
public interface IBadMachine
{
    void Print(string content);
    void Scan(string file);
    void Fax(string number);
}

// ✅ 接口拆分
public interface IPrinter  { void Print(string content); }
public interface IScanner  { void Scan(string file); }
public interface IFax      { void Fax(string number); }

// 简单打印机只需实现 IPrinter
public class SimplePrinter : IPrinter { ... }

// 多功能设备实现多个接口
public interface IMultiFunctionDevice : IPrinter, IScanner, IFax { }
public class MultiFunctionPrinter : IMultiFunctionDevice { ... }
```

📁 源码：`DesignPattern/SOLID/I_InterfaceSegregation.cs`

---

### D - 依赖倒置原则 (Dependency Inversion Principle)

> **高层模块不应依赖低层模块，二者都应依赖抽象。**

#### 核心思想

- 高层模块（业务逻辑）不直接依赖低层模块（数据库、消息服务）的具体实现
- 双方都依赖抽象（接口）
- 这是**依赖注入 (DI)** 的理论基础

#### 代码示例

```csharp
// ❌ 高层直接依赖具体实现
public class BadOrderService
{
    private readonly MySqlDatabase _db = new MySqlDatabase(); // 紧耦合
    public void CreateOrder(string orderId) => _db.Save(orderId);
}

// ✅ 依赖抽象接口
public interface IMessageSender
{
    void Send(string message);
}

public class GoodNotificationService
{
    private readonly IMessageSender _sender;

    public GoodNotificationService(IMessageSender sender)
        => _sender = sender;

    public void Send(string message) => _sender.Send(message);
}

// 运行时可注入 EmailSender 或 SmsSender
var service = new GoodNotificationService(new EmailSender());
```

📁 源码：`DesignPattern/SOLID/D_DependencyInversion.cs`

---

## 二、设计模式

设计模式是前人总结的、可复用的面向对象设计方案。GoF（四人帮）在《设计模式：可复用面向对象软件的基础》中将其分为三类：

```
创建型 (Creational)  → 如何创建对象
结构型 (Structural)  → 如何组合对象
行为型 (Behavioral)  → 对象如何协作
```

---

### 创建型模式

#### 1. 单例模式 (Singleton)

| 项目 | 说明 |
|------|------|
| **意图** | 确保一个类只有一个实例，并提供全局访问点 |
| **适用场景** | 配置管理、日志、数据库连接池、线程池 |
| **关键点** | 私有构造函数 + 静态访问点 |

```csharp
public sealed class SingletonDemo
{
    private static readonly Lazy<SingletonDemo> _instance =
        new Lazy<SingletonDemo>(() => new SingletonDemo());

    private SingletonDemo() { }

    public static SingletonDemo Instance => _instance.Value;
}
```

📁 源码：`Patterns/Creational/Singleton.cs`

---

#### 2. 工厂方法模式 (Factory Method)

| 项目 | 说明 |
|------|------|
| **意图** | 定义创建对象的接口，由子类决定实例化哪个类 |
| **适用场景** | 创建逻辑复杂、需根据条件创建不同产品 |
| **关键点** | 将 `new` 的逻辑从使用者中解耦 |

```csharp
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
```

📁 源码：`Patterns/Creational/FactoryMethod.cs`

---

#### 3. 抽象工厂模式 (Abstract Factory)

| 项目 | 说明 |
|------|------|
| **意图** | 创建相关或依赖对象的家族，无需指定具体类 |
| **适用场景** | UI 主题切换（按钮 + 复选框）、跨平台组件 |
| **与工厂方法的区别** | 工厂方法创建一种产品；抽象工厂创建一族产品 |

```csharp
public interface IUIFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}

// Windows 主题工厂 → 方形按钮 + 方形复选框
public class WindowsUIFactory : IUIFactory { ... }

// Mac 主题工厂 → 圆角按钮 + 圆角复选框
public class MacUIFactory : IUIFactory { ... }
```

📁 源码：`Patterns/Creational/AbstractFactory.cs`

---

#### 4. 建造者模式 (Builder)

| 项目 | 说明 |
|------|------|
| **意图** | 将复杂对象的构建与表示分离，分步构建 |
| **适用场景** | 多可选参数对象、SQL/HTTP 请求构建 |
| **关键点** | 链式调用，最终 `Build()` 返回产品 |

```csharp
var pizza = new PizzaBuilder()
    .SetSize("大")
    .AddTopping("芝士")
    .AddTopping("培根")
    .SetCrust("薄脆")
    .Build();
// → [Pizza] 尺寸:大, 饼底:薄脆, 配料:芝士, 培根
```

📁 源码：`Patterns/Creational/Builder.cs`

---

### 结构型模式

#### 5. 适配器模式 (Adapter)

| 项目 | 说明 |
|------|------|
| **意图** | 将一个类的接口转换成客户期望的另一个接口 |
| **适用场景** | 集成第三方库、遗留系统接口适配 |
| **类比** | 电源适配器：220V → 110V |

```csharp
// 客户端期望 JSON 接口
public interface IJsonSerializer
{
    string Serialize(object data);
}

// 遗留系统只支持 XML
public class LegacyXmlSerializer
{
    public string ToXml(string name, int age) => ...;
}

// 适配器：将 XML 接口包装为 JSON 接口
public class LegacyXmlAdapter : IJsonSerializer
{
    private readonly LegacyXmlSerializer _legacy;
    public string Serialize(object data) { ... }
}
```

📁 源码：`Patterns/Structural/Adapter.cs`

---

#### 6. 装饰器模式 (Decorator)

| 项目 | 说明 |
|------|------|
| **意图** | 动态地给对象添加额外职责，比继承更灵活 |
| **适用场景** | 日志、缓存、权限校验等横切关注点叠加 |
| **关键点** | 装饰器和被装饰对象实现同一接口 |

```
黑咖啡(¥15) → +牛奶(¥3) → +糖(¥1) = 黑咖啡 + 牛奶 + 糖 (¥19)
```

```csharp
ICoffee coffee = new SimpleCoffee();          // 黑咖啡 ¥15
coffee = new MilkDecorator(coffee);           // + 牛奶 ¥3
coffee = new SugarDecorator(coffee);          // + 糖   ¥1
```

📁 源码：`Patterns/Structural/Decorator.cs`

---

#### 7. 外观模式 (Facade)

| 项目 | 说明 |
|------|------|
| **意图** | 为子系统提供统一的高层接口，简化使用 |
| **适用场景** | 复杂子系统的简化入口（启动流程、下单流程） |
| **类比** | 家庭影院一键观影 |

```csharp
public class HomeTheaterFacade
{
    public void WatchMovie(string movie)
    {
        _screen.Down();
        _projector.On();
        _sound.On();
        _sound.SetVolume(8);
    }

    public void EndMovie()
    {
        _sound.Off();
        _projector.Off();
        _screen.Up();
    }
}
```

📁 源码：`Patterns/Structural/Facade.cs`

---

#### 8. 代理模式 (Proxy)

| 项目 | 说明 |
|------|------|
| **意图** | 为其他对象提供代理以控制对该对象的访问 |
| **适用场景** | 懒加载、访问控制、缓存、远程代理 |
| **与装饰器的区别** | 代理控制访问；装饰器增强功能 |

```csharp
public class ImageProxy : IImage
{
    private RealImage _realImage;

    public void Display()
    {
        if (_realImage == null)
            _realImage = new RealImage(_filename); // 首次访问才加载
        _realImage.Display();
    }
}
```

📁 源码：`Patterns/Structural/Proxy.cs`

---

### 行为型模式

#### 9. 策略模式 (Strategy)

| 项目 | 说明 |
|------|------|
| **意图** | 定义一系列算法，封装并使它们可以互相替换 |
| **适用场景** | 支付方式、排序算法、折扣计算 |
| **关键点** | 消除 `if-else` / `switch`，运行时切换行为 |

```csharp
var cart = new ShoppingCart();
cart.SetPaymentStrategy(new CreditCardPayment("6222-****-1234"));
cart.Checkout(299.00m);

cart.SetPaymentStrategy(new WeChatPayment());
cart.Checkout(59.90m);
```

📁 源码：`Patterns/Behavioral/Strategy.cs`

---

#### 10. 观察者模式 (Observer)

| 项目 | 说明 |
|------|------|
| **意图** | 一对多依赖，状态变化时自动通知所有订阅者 |
| **适用场景** | 事件系统、消息推送、MVC 模型-视图绑定 |
| **.NET 中的实现** | `event` 关键字、`IObservable<T>` |

```csharp
var stock = new Stock("AAPL", 150.00m);
stock.Attach(new EmailAlert("user@example.com"));
stock.Attach(new SmsAlert("138****8888"));

stock.SetPrice(155.00m);  // 自动通知所有观察者
```

📁 源码：`Patterns/Behavioral/Observer.cs`

---

#### 11. 命令模式 (Command)

| 项目 | 说明 |
|------|------|
| **意图** | 将请求封装为对象，支持撤销、队列、日志 |
| **适用场景** | 撤销/重做、任务队列、遥控器 |
| **关键点** | 每个命令实现 `Execute()` 和 `Undo()` |

```csharp
var editor = new TextEditor();
var history = new CommandHistory();

var cmd = new InsertTextCommand(editor, "Hello");
cmd.Execute();
history.Push(cmd);

history.Undo();  // 撤销 "Hello"
```

📁 源码：`Patterns/Behavioral/Command.cs`

---

#### 12. 模板方法模式 (Template Method)

| 项目 | 说明 |
|------|------|
| **意图** | 父类定义算法骨架，子类实现具体步骤 |
| **适用场景** | 固定流程、可变步骤（数据导入、报表生成） |
| **关键点** | 钩子方法（Hook）允许子类选择性覆盖 |

```
泡茶/泡咖啡流程：
  烧开水 → [冲泡] → 倒入杯中 → [加调料(可选)]
              ↑ 子类实现      ↑ 钩子方法
```

📁 源码：`Patterns/Behavioral/TemplateMethod.cs`

---

#### 13. 状态模式 (State)

| 项目 | 说明 |
|------|------|
| **意图** | 对象内部状态改变时改变其行为 |
| **适用场景** | 订单状态机、工作流、游戏角色状态 |
| **关键点** | 用多态替代大量 `if-else` |

```
订单状态流转：
Pending → Pay() → Paid → Ship() → Shipped → Deliver() → Delivered
```

📁 源码：`Patterns/Behavioral/State.cs`

---

## 三、SOLID 与设计模式的关系

```mermaid
graph LR
    SOLID["SOLID 原则<br/>(设计指导思想)"]
    Patterns["设计模式<br/>(具体解决方案)"]
    Code["高质量代码"]

    SOLID --> Patterns
    Patterns --> Code
```

| SOLID 原则 | 体现该原则的设计模式 |
|------------|---------------------|
| **S** 单一职责 | 每个模式类职责明确 |
| **O** 开闭原则 | 策略、装饰器、工厂方法 |
| **L** 里氏替换 | 所有基于接口/继承的模式 |
| **I** 接口隔离 | 适配器、抽象工厂 |
| **D** 依赖倒置 | 工厂、策略、观察者 |

**简单理解：**

- **SOLID** 告诉你"为什么"要这样设计（原则层面）
- **设计模式** 告诉你"怎么做"（实践层面）

---

## 四、学习建议

### 学习路径

```
1. 先理解 SOLID 五大原则（指导思想）
       ↓
2. 再学常用设计模式（具体方案）
       ↓
3. 在实际项目中识别和应用
       ↓
4. 避免过度设计（YAGNI 原则）
```

### 模式速查表

| 分类 | 模式 | 一句话记忆 |
|------|------|-----------|
| 创建型 | 单例 | 全局只要一个 |
| 创建型 | 工厂方法 | 子类决定创建什么 |
| 创建型 | 抽象工厂 | 创建一族相关产品 |
| 创建型 | 建造者 | 分步组装复杂对象 |
| 结构型 | 适配器 | 接口转换器 |
| 结构型 | 装饰器 | 动态叠加功能 |
| 结构型 | 外观 | 一键简化复杂操作 |
| 结构型 | 代理 | 控制对象访问 |
| 行为型 | 策略 | 算法可互换 |
| 行为型 | 观察者 | 变化自动通知 |
| 行为型 | 命令 | 操作可撤销 |
| 行为型 | 模板方法 | 固定流程可变步骤 |
| 行为型 | 状态 | 状态驱动行为 |

### 注意事项

1. **不要过度设计** — 简单场景用简单方案，模式是解决特定问题的工具
2. **每个 Demo 都包含 ❌ 坏例子 和 ✅ 好例子** — 对比学习效果更好
3. **运行 `Program.cs`** — 观察每个模式的控制台输出，加深理解
4. **结合真实项目** — 在代码中识别已有的模式应用（如 ASP.NET Core 的 DI 容器）

---

## 模式对比：容易混淆的组合

| 对比 | 区别 |
|------|------|
| **工厂方法 vs 抽象工厂** | 工厂方法创建一种产品；抽象工厂创建一族相关产品 |
| **装饰器 vs 代理** | 装饰器增强功能；代理控制访问 |
| **策略 vs 状态** | 策略由客户端切换；状态由对象自身切换 |
| **模板方法 vs 策略** | 模板方法用继承；策略用组合 |

---

*文档与代码同步更新，最后修改：2026-07-10*
