using System;

namespace DesignPattern.DDD.Shared
{
    /// <summary>
    /// 领域事件：领域中发生的、领域专家关心的事情。
    /// </summary>
    public abstract class DomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.Now;
    }

    /// <summary>
    /// 聚合根标记接口。
    /// </summary>
    public interface IAggregateRoot { }
}
