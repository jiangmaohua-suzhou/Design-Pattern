using System;
using System.Collections.Generic;
using DesignPattern.DDD.Aggregates.Order;

namespace DesignPattern.DDD.Repositories
{
    /// <summary>
    /// 仓储：以聚合根为单位的持久化抽象，领域层定义接口，基础设施层实现。
    /// </summary>
    public interface IOrderRepository
    {
        void Save(Order order);
        Order GetById(Guid id);
    }

    /// <summary>
    /// 内存仓储实现（演示用）。生产环境由 EF Core / Dapper 等实现。
    /// </summary>
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly Dictionary<Guid, Order> _store = new Dictionary<Guid, Order>();

        public void Save(Order order) => _store[order.Id] = order;

        public Order GetById(Guid id)
        {
            if (!_store.TryGetValue(id, out var order))
                throw new KeyNotFoundException($"订单 {id} 不存在");
            return order;
        }
    }
}
