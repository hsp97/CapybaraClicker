using System;
using UnityEngine;

// 클릭 파워, 자동 파워와 재화(골드·젬) 같은 게임 전역 값을 들고 있는 매니저
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    [SerializeField] private double _gold;
    [SerializeField] private double _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public double Gold => _gold;
    public double Gem => _gem;

    // 재화가 바뀌면 알린다. 매니저는 UI를 모르고 구독자가 스스로 갱신한다
    public event Action OnCurrencyChanged;

    // 재화를 늘린다
    public void AddCurrency(CurrencyType type, double amount)
    {
        // 0 이하의 값은 무시한다
        if (amount <= 0)
        {
            return;
        }

        // 종류에 맞는 재화를 늘린다
        if (type == CurrencyType.Gold)
        {
            _gold += amount;
        }
        else
        {
            _gem += amount;
        }

        // 구독자에게 재화 변경을 알린다
        OnCurrencyChanged?.Invoke();
    }

    // 재화가 충분하면 쓰고 true, 모자라면 그대로 두고 false를 돌려준다
    public bool TrySpendCurrency(CurrencyType type, double amount)
    {
        // 0 미만의 값은 거절한다
        if (amount < 0)
        {
            return false;
        }

        // 잔액이 모자라면 거절한다
        double current = type == CurrencyType.Gold ? _gold : _gem;
        if (current < amount)
        {
            return false;
        }

        // 종류에 맞는 재화를 줄인다
        if (type == CurrencyType.Gold)
        {
            _gold -= amount;
        }
        else
        {
            _gem -= amount;
        }

        // 구독자에게 재화 변경을 알린다
        OnCurrencyChanged?.Invoke();

        return true;
    }
}
