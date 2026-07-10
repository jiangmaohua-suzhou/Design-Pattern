using System;
using System.Collections.Generic;
using DesignPattern.DDD.Shared;

namespace DesignPattern.DDD.ValueObjects
{
    /// <summary>
    /// 值对象：金额。封装货币运算规则，避免 decimal 散落各处。
    /// </summary>
    public sealed class Money : ValueObject
    {
        public decimal Amount { get; }
        public string Currency { get; }

        public Money(decimal amount, string currency = "CNY")
        {
            if (amount < 0)
                throw new ArgumentException("金额不能为负数");
            Amount = amount;
            Currency = currency ?? throw new ArgumentNullException(nameof(currency));
        }

        public static Money Zero => new Money(0);

        public Money Add(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount + other.Amount, Currency);
        }

        public Money Subtract(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount - other.Amount, Currency);
        }

        public Money Multiply(int quantity) => new Money(Amount * quantity, Currency);

        private void EnsureSameCurrency(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"货币不一致: {Currency} vs {other.Currency}");
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }

        public override string ToString() => $"{Currency} {Amount:F2}";
    }
}
