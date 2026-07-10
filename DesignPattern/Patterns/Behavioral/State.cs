using System;

namespace DesignPattern.Patterns.Behavioral
{
    /// <summary>
    /// 状态模式 (State)
    /// 允许对象在内部状态改变时改变其行为，对象看起来好像修改了它的类。
    /// 适用场景：订单状态机、工作流、游戏角色状态、TCP 连接状态。
    /// </summary>
    public static class StateDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 状态模式 (State) ===");

            var order = new OrderContext();

            order.Pay();       // Pending → Paid
            order.Ship();      // Paid → Shipped
            order.Deliver();   // Shipped → Delivered
            order.Cancel();    // Delivered 状态无法取消
        }
    }

    public class OrderContext
    {
        private IOrderState _state;

        public OrderContext() => _state = new PendingState(this);

        public void SetState(IOrderState state) => _state = state;

        public void Pay() => _state.Pay();
        public void Ship() => _state.Ship();
        public void Deliver() => _state.Deliver();
        public void Cancel() => _state.Cancel();
    }

    public interface IOrderState
    {
        void Pay();
        void Ship();
        void Deliver();
        void Cancel();
    }

    public class PendingState : IOrderState
    {
        private readonly OrderContext _context;
        public PendingState(OrderContext context) => _context = context;

        public void Pay()
        {
            Console.WriteLine("[Pending] 支付成功 → 已付款");
            _context.SetState(new PaidState(_context));
        }

        public void Ship() => Console.WriteLine("[Pending] 请先付款");
        public void Deliver() => Console.WriteLine("[Pending] 请先付款并发货");
        public void Cancel() => Console.WriteLine("[Pending] 订单已取消");
    }

    public class PaidState : IOrderState
    {
        private readonly OrderContext _context;
        public PaidState(OrderContext context) => _context = context;

        public void Pay() => Console.WriteLine("[Paid] 已付款，无需重复支付");
        public void Ship()
        {
            Console.WriteLine("[Paid] 发货 → 运输中");
            _context.SetState(new ShippedState(_context));
        }
        public void Deliver() => Console.WriteLine("[Paid] 请先发货");
        public void Cancel() => Console.WriteLine("[Paid] 已付款订单取消，发起退款");
    }

    public class ShippedState : IOrderState
    {
        private readonly OrderContext _context;
        public ShippedState(OrderContext context) => _context = context;

        public void Pay() => Console.WriteLine("[Shipped] 已付款");
        public void Ship() => Console.WriteLine("[Shipped] 已在运输中");
        public void Deliver()
        {
            Console.WriteLine("[Shipped] 签收 → 已完成");
            _context.SetState(new DeliveredState());
        }
        public void Cancel() => Console.WriteLine("[Shipped] 运输中无法取消");
    }

    public class DeliveredState : IOrderState
    {
        public void Pay() => Console.WriteLine("[Delivered] 订单已完成");
        public void Ship() => Console.WriteLine("[Delivered] 订单已完成");
        public void Deliver() => Console.WriteLine("[Delivered] 已签收");
        public void Cancel() => Console.WriteLine("[Delivered] 已完成订单无法取消");
    }
}
