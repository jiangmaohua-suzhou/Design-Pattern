using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DesignPattern.DDD.Shared;

namespace DesignPattern.DDD.ValueObjects
{
    /// <summary>
    /// 值对象：商品编码。在值对象中封装校验逻辑。
    /// </summary>
    public sealed class ProductCode : ValueObject
    {
        public string Value { get; }

        public ProductCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("商品编码不能为空");
            if (!Regex.IsMatch(value, @"^[A-Z]{2}-\d{4}$"))
                throw new ArgumentException("商品编码格式应为 XX-0000，如 PH-1001");

            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }
}
