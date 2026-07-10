using System.Collections.Generic;
using DesignPattern.DDD.Shared;

namespace DesignPattern.DDD.ValueObjects
{
    /// <summary>
    /// 值对象：收货地址。没有独立生命周期，随订单一起创建和销毁。
    /// </summary>
    public sealed class Address : ValueObject
    {
        public string Province { get; }
        public string City { get; }
        public string Street { get; }
        public string ZipCode { get; }

        public Address(string province, string city, string street, string zipCode)
        {
            Province = province;
            City = city;
            Street = street;
            ZipCode = zipCode;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Province;
            yield return City;
            yield return Street;
            yield return ZipCode;
        }

        public override string ToString() => $"{Province}{City}{Street} ({ZipCode})";
    }
}
