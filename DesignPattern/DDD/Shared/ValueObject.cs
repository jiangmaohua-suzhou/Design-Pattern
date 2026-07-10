using System.Collections.Generic;
using System.Linq;

namespace DesignPattern.DDD.Shared
{
    /// <summary>
    /// 值对象基类：无唯一标识，通过属性值判断相等，不可变。
    /// </summary>
    public abstract class ValueObject
    {
        protected abstract IEnumerable<object> GetEqualityComponents();

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != GetType())
                return false;

            var other = (ValueObject)obj;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Aggregate(0, (hash, obj) => hash ^ (obj?.GetHashCode() ?? 0));
        }
    }
}
