using System;

// 골드·젬 잔액을 들고 늘리거나 쓰고, 바뀌면 이벤트로 알리는 매니저
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    // 재화 종류의 현재 잔액을 돌려준다
    public double Get(CurrencyType type) => _balances[(int)type];

    // 잔액이 바뀔 때마다 바뀐 종류를 담아 한 번 호출되는 이벤트.
    public event Action<CurrencyType> OnCurrencyChanged;

    // 재화를 늘린다
    public void AddCurrency(CurrencyType type, double amount)
    {
        // 0 이하의 값은 무시한다
        if (amount <= 0)
        {
            return;
        }

        _balances[(int)type] += amount;

        // 구독자에게 재화 변경을 알린다
        OnCurrencyChanged?.Invoke(type);
    }

    // 재화가 충분하면 쓰고 true, 모자라면 그대로 두고 false를 돌려준다
    public bool TrySpendCurrency(CurrencyType type, double amount)
    {
        // 0 미만의 값이나 잔액보다 큰 값은 거절한다
        if (amount < 0 || Get(type) < amount)
        {
            return false;
        }

        _balances[(int)type] -= amount;

        // 구독자에게 재화 변경을 알린다
        OnCurrencyChanged?.Invoke(type);

        return true;
    }
}