# DDD 领域驱动设计 学习指南

> 基于 C# (.NET Framework 4.7.2) 的可运行示例，以「订单」限界上下文演示 DDD 战略设计与战术设计。

---

## 目录

- [什么是 DDD](#什么是-ddd)
- [项目结构](#项目结构)
- [一、战略设计](#一战略设计)
  - [通用语言](#1-通用语言-ubiquitous-language)
  - [限界上下文](#2-限界上下文-bounded-context)
  - [子域划分](#3-子域划分)
  - [上下文映射](#4-上下文映射)
- [二、战术设计](#二战术设计)
  - [值对象 Value Object](#1-值对象-value-object)
  - [实体 Entity](#2-实体-entity)
  - [聚合与聚合根](#3-聚合与聚合根-aggregate)
  - [领域服务 Domain Service](#4-领域服务-domain-service)
  - [仓储 Repository](#5-仓储-repository)
  - [领域事件 Domain Event](#6-领域事件-domain-event)
  - [应用服务 Application Service](#7-应用服务-application-service)
- [三、分层架构](#三分层架构)
- [四、完整业务流程](#四完整业务流程)
- [五、DDD 与 SOLID / 设计模式的关系](#五ddd-与-solid--设计模式的关系)
- [六、学习建议](#六学习建议)

---

## 什么是 DDD

**领域驱动设计（Domain-Driven Design）** 由 Eric Evans 在 2003 年提出，核心思想是：

> **将软件设计的重心放在业务领域（Domain）上，让代码结构反映业务语言和业务规则。**

DDD 分为两个层面：

| 层面 | 关注点 | 典型产出 |
|------|--------|----------|
| **战略设计** | 宏观：如何拆分大型系统 | 限界上下文、上下文映射、子域 |
| **战术设计** | 微观：如何组织领域代码 | 实体、值对象、聚合、仓储、领域事件 |

### 什么时候用 DDD？

| 适合 | 不适合 |
|------|--------|
| 业务逻辑复杂、规则多 | 简单 CRUD、报表系统 |
| 团队与领域专家需要紧密协作 | 技术驱动的工具型项目 |
| 长期演进的大型系统 | 生命周期短的原型 |

---

## 项目结构

```
DDD/
├── Shared/                          # 基础设施抽象
│   ├── Entity.cs                    # 实体基类
│   ├── ValueObject.cs               # 值对象基类
│   └── DomainEvent.cs               # 领域事件基类
├── ValueObjects/                    # 值对象
│   ├── Money.cs                     # 金额
│   ├── Address.cs                   # 地址
│   └── ProductCode.cs               # 商品编码
├── Aggregates/Order/                # 订单聚合
│   ├── Order.cs                     # 聚合根 ⭐
│   ├── OrderItem.cs                 # 聚合内实体
│   └── OrderStatus.cs               # 状态枚举
├── DomainEvents/                    # 领域事件
│   └── OrderEvents.cs
├── DomainServices/                  # 领域服务
│   └── PricingService.cs            # VIP 满减规则
├── Repositories/                    # 仓储
│   └── IOrderRepository.cs
├── Application/                     # 应用层
│   └── OrderApplicationService.cs   # 用例编排
└── DDDDemo.cs                       # 演示入口
```

---

## 一、战略设计

战略设计解决「如何把大系统拆对」的问题。

### 1. 通用语言 (Ubiquitous Language)

团队（开发 + 产品 + 领域专家）使用**统一的业务术语**，并体现在代码命名中。

| 业务术语 | 代码中的体现 |
|----------|-------------|
| 下单 | `Order.Place()` |
| 付款 | `Order.Pay()` |
| 发货 | `Order.Ship()` |
| 满减 | `PricingService.CalculateVipDiscount()` |
| 订单项 | `OrderItem` |

**原则**：如果业务专家说「下单」，代码里就不应该叫 `Submit()` 或 `Create()`。

---

### 2. 限界上下文 (Bounded Context)

一个限界上下文是模型的**边界**，在边界内所有术语有明确、一致的含义。

```
┌─────────────────────┐   ┌─────────────────────┐   ┌─────────────────────┐
│   销售上下文 (Sales) │   │  物流上下文 (Shipping)│   │ 库存上下文 (Inventory)│
│                     │   │                     │   │                     │
│  Order = 客户购买意向│   │  Shipment = 包裹运输 │   │  Stock = 可售数量    │
│  Customer           │   │  Carrier            │   │  Warehouse          │
│  Product            │   │  Route              │   │  Reserve            │
└─────────────────────┘   └─────────────────────┘   └─────────────────────┘
```

> 同一个词「Order」在销售上下文是「购买意向」，在物流上下文可能是「发货单」—— 它们不是同一个概念。

本项目的 `Aggregates/Order/` 就是**销售限界上下文**的核心。

---

### 3. 子域划分

| 子域类型 | 说明 | 示例 |
|----------|------|------|
| **核心域** | 业务竞争力所在，重点投入 | 定价引擎、推荐算法 |
| **支撑域** | 必需但非核心竞争力 | 订单管理、客户管理 |
| **通用域** | 行业通用，可外购 | 支付、短信、邮件 |

---

### 4. 上下文映射

描述不同限界上下文之间的协作关系：

| 关系 | 说明 | 示例 |
|------|------|------|
| **合作关系** | 两个团队共同演进 | 销售 ↔ 库存 |
| **客户-供应商** | 上游下游关系 | 销售（客户）← 库存（供应商） |
| **防腐层 (ACL)** | 隔离外部模型，防止污染 | 对接第三方支付 API |
| **开放主机服务** | 对外暴露标准协议 | 公共 API |
| **发布语言** | 共享的集成协议 | 公共事件格式 |

---

## 二、战术设计

战术设计是 DDD 在代码层面的具体构建块。

### 1. 值对象 (Value Object)

**特征**：
- 无唯一标识，通过属性值判断相等
- **不可变**（Immutable）
- 可自由复制和替换
- 封装校验逻辑

**代码示例** (`DDD/ValueObjects/Money.cs`)：

```csharp
public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money Add(Money other) { ... }      // 运算返回新对象
    public Money Multiply(int quantity) { ... }
}
```

**识别值对象的方法**：
- 问：「如果两个对象的属性完全相同，它们是同一个东西吗？」
- 金额 100 元和另一个金额 100 元 → **是同一个概念** → 值对象
- 两个不同 ID 的订单 → **不是同一个东西** → 实体

| 值对象 | 说明 |
|--------|------|
| `Money` | 封装货币运算，禁止裸 `decimal` |
| `Address` | 地址没有独立生命周期 |
| `ProductCode` | 编码格式校验 `XX-0000` |

---

### 2. 实体 (Entity)

**特征**：
- 有唯一标识（ID）
- 即使属性相同，ID 不同就是不同对象
- 有生命周期（创建 → 修改 → 销毁）

**代码示例** (`DDD/Aggregates/Order/OrderItem.cs`)：

```csharp
public class OrderItem : Entity<Guid>
{
    public ProductCode ProductCode { get; private set; }
    public Money UnitPrice { get; private set; }
    public int Quantity { get; private set; }
}
```

---

### 3. 聚合与聚合根 (Aggregate)

**聚合**是一组紧密关联的对象，作为**数据修改的单元**。

**聚合根 (Aggregate Root)** 是聚合的入口，外部只能通过聚合根访问聚合内的对象。

```
Order (聚合根)
├── OrderItem 1
├── OrderItem 2
└── OrderItem 3
```

**规则**：
1. 外部只能通过聚合根引用聚合内的对象
2. 聚合之间通过 ID 引用，不直接持有对象
3. 一个事务只修改一个聚合
4. 聚合根负责维护业务不变量

**代码示例** (`DDD/Aggregates/Order/Order.cs`)：

```csharp
public class Order : Entity<Guid>, IAggregateRoot
{
    private readonly List<OrderItem> _items = new List<OrderItem>();

    // ✅ 通过聚合根添加订单项
    public void AddItem(ProductCode code, string name, Money price, int qty) { ... }

    // ✅ 状态转换 + 不变量校验
    public void Place()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("订单至少包含一个商品");
        Status = OrderStatus.Placed;
        AddDomainEvent(new OrderPlacedEvent(...));
    }

    // ✅ 已下单后禁止修改
    public void Pay()
    {
        if (Status != OrderStatus.Placed)
            throw new InvalidOperationException("只有已下单的订单才能付款");
        ...
    }
}
```

**状态流转**：

```
Draft → Place() → Placed → Pay() → Paid → Ship() → Shipped → Complete() → Completed
  ↓                  ↓
Cancel()          Cancel()
  ↓                  ↓
Cancelled         Cancelled (退款)
```

---

### 4. 领域服务 (Domain Service)

当一段业务逻辑**不属于任何单一实体或值对象**时，使用领域服务。

**判断标准**：
- 操作涉及多个聚合？
- 是无状态的操作？
- 是核心业务规则？

**代码示例** (`DDD/DomainServices/PricingService.cs`)：

```csharp
// VIP 满减：涉及客户等级 + 订单金额，不属于 Order 单独的职责
public class PricingService
{
    public Money CalculateVipDiscount(Order order, bool isVipCustomer)
    {
        if (!isVipCustomer) return Money.Zero;
        if (order.Subtotal().Amount >= 200)
            return new Money(30);  // 满 200 减 30
        return Money.Zero;
    }
}
```

---

### 5. 仓储 (Repository)

**仓储**以聚合根为单位提供持久化抽象，让领域层不感知数据库细节。

```
领域层定义接口  →  IOrderRepository
基础设施层实现  →  InMemoryOrderRepository / EfOrderRepository
```

**代码示例** (`DDD/Repositories/IOrderRepository.cs`)：

```csharp
public interface IOrderRepository
{
    void Save(Order order);       // 以聚合根为单位保存
    Order GetById(Guid id);
}
```

**原则**：
- 只为聚合根创建仓储
- 不为 `OrderItem` 单独创建仓储
- 领域层定义接口，基础设施层实现（依赖倒置）

---

### 6. 领域事件 (Domain Event)

**领域事件**表示领域中发生的、领域专家关心的事情。

**用途**：
- 解耦聚合之间的副作用
- 最终一致性（跨聚合协作）
- 审计日志、通知

**代码示例** (`DDD/DomainEvents/OrderEvents.cs`)：

```csharp
public class OrderPlacedEvent : DomainEvent
{
    public Guid OrderId { get; }
    public string CustomerName { get; }
    public decimal TotalAmount { get; }
}
```

**事件流**：

```
Order.Place()  →  产生 OrderPlacedEvent  →  通知库存扣减 / 发送确认邮件
Order.Pay()    →  产生 OrderPaidEvent    →  触发发货流程
Order.Ship()   →  产生 OrderShippedEvent  →  通知客户物流信息
```

---

### 7. 应用服务 (Application Service)

**应用服务**编排用例流程，**不包含业务规则**。

| 应用服务负责 | 领域层负责 |
|-------------|-----------|
| 开启/提交事务 | 业务规则校验 |
| 调用领域对象 | 状态转换 |
| 发布领域事件 | 不变量维护 |
| 调用仓储 | 计算逻辑 |

**代码示例** (`DDD/Application/OrderApplicationService.cs`)：

```csharp
public Guid PlaceOrder(PlaceOrderCommand command)
{
    // 1. 组装领域对象
    var order = Order.CreateDraft(command.CustomerName, address);
    foreach (var item in command.Items)
        order.AddItem(...);

    // 2. 调用领域服务
    var discount = _pricingService.CalculateVipDiscount(order, command.IsVip);
    order.ApplyDiscount(discount);

    // 3. 执行业务操作
    order.Place();

    // 4. 持久化 + 发布事件
    _orderRepository.Save(order);
    _eventDispatcher.Dispatch(order.DomainEvents);
    order.ClearDomainEvents();

    return order.Id;
}
```

---

## 三、分层架构

```
┌──────────────────────────────────────────────┐
│              用户接口层 (UI / API)              │  ← Controller、页面
├──────────────────────────────────────────────┤
│              应用层 (Application)              │  ← OrderApplicationService
├──────────────────────────────────────────────┤
│              领域层 (Domain)                    │  ← Order, Money, PricingService
├──────────────────────────────────────────────┤
│              基础设施层 (Infrastructure)        │  ← InMemoryOrderRepository, EF, MQ
└──────────────────────────────────────────────┘
```

**依赖方向**：上层依赖下层，领域层是核心，不依赖任何外层。

```
UI → Application → Domain ← Infrastructure
```

---

## 四、完整业务流程

运行 `DDDDemo.Run()` 可以看到以下流程：

```
1. VIP 客户下单
   ├── 创建草稿订单 (Order.CreateDraft)
   ├── 添加商品 (Order.AddItem)
   ├── 计算 VIP 满减 (PricingService)
   ├── 下单 (Order.Place) → 触发 OrderPlacedEvent
   └── 保存 (Repository.Save)

2. 付款
   ├── 加载聚合 (Repository.GetById)
   ├── 付款 (Order.Pay) → 触发 OrderPaidEvent
   └── 保存

3. 发货
   ├── Order.Ship() → 触发 OrderShippedEvent
   └── 保存

4. 不变量保护
   ├── 已下单后 AddItem → 被拦截 ❌
   └── 已发货后再次 Ship → 被拦截 ❌
```

---

## 五、DDD 与 SOLID / 设计模式的关系

| DDD 概念 | 关联的 SOLID / 模式 |
|----------|-------------------|
| 聚合根封装 | 单一职责 (S)、封装 |
| 仓储接口 | 依赖倒置 (D) |
| 领域事件 | 观察者模式 |
| 工厂方法 `Order.CreateDraft()` | 工厂方法模式 |
| 值对象不可变 | 防御性编程 |
| 应用服务编排 | 外观模式 |
| 状态转换 | 状态模式 |

DDD 不是替代 SOLID 和设计模式，而是在**领域层面**提供更高层次的组织方式。

---

## 六、学习建议

### 学习路径

```
1. 理解战略设计概念（通用语言、限界上下文）
       ↓
2. 掌握战术构建块（实体、值对象、聚合）
       ↓
3. 运行 DDDDemo，跟踪完整业务流程
       ↓
4. 阅读 Order.cs，理解聚合如何保护不变量
       ↓
5. 尝试为项目添加新的限界上下文（如库存）
```

### 战术构建块速查

| 构建块 | 一句话 | 判断方法 |
|--------|--------|----------|
| 值对象 | 用属性描述的东西 | 没有 ID，可替换 |
| 实体 | 有身份的东西 | 有 ID，有生命周期 |
| 聚合根 | 一致性边界 | 事务修改的最小单元 |
| 领域服务 | 跨实体的业务规则 | 不属于任何单一对象 |
| 仓储 | 聚合的持久化 | 只为聚合根创建 |
| 领域事件 | 已发生的重要事实 | 过去时命名 `OrderPlaced` |
| 应用服务 | 用例编排 | 薄薄一层，无业务逻辑 |

### 常见误区

| 误区 | 正确做法 |
|------|----------|
| 所有类都是实体 | 优先识别值对象 |
| 一个聚合很大 | 聚合尽量小，通过 ID 引用 |
| 业务逻辑写在 Service | 业务规则放在领域对象中 |
| 每个表一个仓储 | 只为聚合根创建仓储 |
| 过度设计 | 简单 CRUD 不需要 DDD |

---

## 运行演示

```bash
# Visual Studio 按 F5，或命令行：
msbuild DesignPattern.csproj /p:Configuration=Debug
bin\Debug\DesignPattern.exe
```

程序会依次运行 SOLID、设计模式、DDD 全部演示。DDD 部分在输出末尾。

---

*文档与代码同步更新，最后修改：2026-07-10*
