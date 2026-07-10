using System;
using System.Collections.Generic;

namespace DesignPattern.DDD.Shared
{
    /// <summary>
    /// 实体基类：通过唯一标识区分，即使属性相同也是不同对象。
    /// </summary>
    public abstract class Entity<TId>
    {
        public TId Id { get; protected set; }

        protected Entity(TId id)
        {
            Id = id;
        }

        public override bool Equals(object obj)
        {
            if (obj is Entity<TId> other)
                return EqualityComparer<TId>.Default.Equals(Id, other.Id);
            return false;
        }

        public override int GetHashCode() => EqualityComparer<TId>.Default.GetHashCode(Id);
    }
}
