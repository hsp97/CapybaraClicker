using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 골드·젬 잔액을 들고 늘리거나 쓰고, 바뀌면 이벤트로 알리는 매니저
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private const string LoginSceneName = "LoginScene";

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    private ICurrencyRepository _repository;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 파괴될 인스턴스는 불러오지 않는다
        if (Instance != this)
        {
            return;
        }

        // 로그인한 이메일이 없으면 0으로 채워 두고 로그인 씬으로 돌아간다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 재화를 불러오지 않고 LoginScene을 엽니다.");
            for (int i = 0; i < _balances.Length; i++)
            {
                _balances[i] = new Currency((CurrencyType)i, 0);
            }

            // 다른 매니저가 이미 열기 시작했으면 다시 열지 않는다
            if (!SceneManager.GetSceneByName(LoginSceneName).IsValid())
            {
                SceneManager.LoadScene(LoginSceneName);
            }

            return;
        }

        // 로그인한 계정의 저장소를 만든다
        // PLAYER DATA 통합 저장소
        _repository = PlayerDataManager.Instance.CurrencyRepository;

        // UI가 Start에서 처음 값을 그리기 전에 저장된 잔액을 불러온다
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    // 재화 종류의 현재 잔액을 돌려준다
    public Currency Get(CurrencyType type) => _balances[(int)type];

    // 잔액이 바뀔 때마다 바뀐 종류를 담아 한 번 호출되는 이벤트.
    public event Action<CurrencyType> OnCurrencyChanged;

    // 재화를 늘린다
    public void AddCurrency(Currency amount)
    {
        // 0은 무시한다 (음수는 Currency가 만들 때 막는다)
        if (amount.IsZero)
        {
            return;
        }

        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(_balances[index]);

        // 구독자에게 재화 변경을 알린다
        OnCurrencyChanged?.Invoke(amount.Type);
    }

    // 재화가 충분하면 쓰고 true, 모자라면 그대로 두고 false를 돌려준다
    public bool TrySpendCurrency(Currency cost)
    {
        // 잔액보다 큰 값은 거절한다
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        _balances[index] -= cost;

        // 바뀐 잔액을 저장한다
        // 자동 저장으로 변경
        _repository.Save(_balances[index]);

        // 구독자에게 재화 변경을 알린다
        OnCurrencyChanged?.Invoke(cost.Type);

        return true;
    }
}