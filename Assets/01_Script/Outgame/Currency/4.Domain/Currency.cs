using System;

// 재화 종류와 금액을 한 값으로 묶은, 만든 뒤에는 바뀌지 않는 값 객체


// DDD 에서의 값 객체
// C#의 연산자 오버로딩
public sealed class Currency : IEquatable<Currency>, IComparable<Currency>
{
    public CurrencyType Type { get; }
    public double Amount { get; }

    public bool IsZero => Amount == 0;

    public Currency(CurrencyType type, double amount)
    {
        // Count와 정의되지 않은 종류는 막는다
        if (type == CurrencyType.Count || !Enum.IsDefined(typeof(CurrencyType), type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "정의되지 않은 재화 종류입니다.");
        }

        // NaN, 무한대, 음수 금액은 막는다
        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 0 이상의 유한한 수여야 합니다.");
        }

        // -0은 0으로 맞춰 같은 값이 같은 해시를 갖게 한다
        Type = type;
        Amount = amount == 0 ? 0 : amount;
    }

    public static Currency operator +(Currency left, Currency right)
    {
        // 같은 종류인지 확인한 뒤 금액을 더한다
        EnsureSameType(left, right);
        return new Currency(left.Type, left.Amount + right.Amount);
    }

    public static Currency operator -(Currency left, Currency right)
    {
        // 같은 종류인지 확인한 뒤 금액을 빼고, 음수가 되면 0에서 멈춘다
        EnsureSameType(left, right);
        return new Currency(left.Type, Math.Max(0, left.Amount - right.Amount));
    }

    public static Currency operator *(Currency currency, double multiplier)
    {
        // 금액에 배율을 곱한다 (잘못된 결과는 생성자가 막는다)
        if (currency is null)
        {
            throw new ArgumentNullException(nameof(currency));
        }

        return new Currency(currency.Type, currency.Amount * multiplier);
    }

    public static Currency operator *(double multiplier, Currency currency)
    {
        // 순서만 바꿔 같은 곱셈을 쓴다
        return currency * multiplier;
    }

    public static bool operator ==(Currency left, Currency right)
    {
        // 둘 다 null이면 같고, 한쪽만 null이면 다르다
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    public static bool operator !=(Currency left, Currency right)
    {
        return !(left == right);
    }

    public static bool operator <(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount < right.Amount;
    }

    public static bool operator >(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount > right.Amount;
    }

    public static bool operator <=(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount <= right.Amount;
    }

    public static bool operator >=(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount >= right.Amount;
    }

    public int CompareTo(Currency other)
    {
        // null보다는 항상 크다고 본다
        if (other is null)
        {
            return 1;
        }

        // 같은 종류끼리만 금액을 비교한다
        EnsureSameType(this, other);
        return Amount.CompareTo(other.Amount);
    }

    public bool Equals(Currency other)
    {
        // 종류와 금액이 모두 같아야 같은 값이다
        if (other is null)
        {
            return false;
        }

        return Type == other.Type && Amount == other.Amount;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Currency);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Amount);
    }

    public string ToFormattedString()
    {
        // 게임 전체에서 쓰는 숫자 줄임 형식(1.50K)을 그대로 따른다
        return Amount.ToFormattedString();
    }

    public override string ToString()
    {
        // 화면 글자는 한 형식만 쓰도록 ToFormattedString을 따른다
        return ToFormattedString();
    }

    private static void EnsureSameType(Currency left, Currency right)
    {
        // null과 다른 종류끼리의 계산은 막는다
        if (left is null || right is null)
        {
            throw new ArgumentNullException(left is null ? nameof(left) : nameof(right));
        }

        if (left.Type != right.Type)
        {
            throw new InvalidOperationException($"다른 종류의 재화끼리는 계산할 수 없습니다: {left.Type}, {right.Type}");
        }
    }
}
