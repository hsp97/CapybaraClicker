
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 원격 저장 방식 (게임 서버, Supabase 등을 갈아 끼운다)
    private readonly IPlayerDataSource _source;

    public PlayerDataRepository(IPlayerDataSource source)
    {
        _source = source;
    }

    // 마지막 저장 뒤에 바뀐 값이 있는지 (없으면 저장 요청을 보내지 않는다)
    private bool _isDirty;

    // 저장 요청이 서버로 나가는 중인지 (동시에 두 개를 보내지 않는다)
    private bool _isSaving;

    // 서버에서 데이터를 한 번이라도 받았는지 (못 받았으면 빈 값으로 덮어쓰지 않도록 저장을 막는다)
    private bool _isLoaded;

    public async UniTask LoadAsync()
    {
        _data = await _source.LoadAsync();
        _isDirty = false;
        _isLoaded = true;
    }

    public async UniTask SaveAsync()
    {
        // 불러오기 전이거나 이미 저장 중이면 바로 돌아온다 (바뀐 값은 아래 반복문이 이어서 올린다)
        if (!_isLoaded || _isSaving)
        {
            return;
        }

        _isSaving = true;

        try
        {
            // 저장하는 동안 또 바뀐 값이 있으면 순서대로 한 번 더 올린다
            while (_isDirty)
            {
                _isDirty = false;

                try
                {
                    await _source.SaveAsync(_data);
                }
                catch
                {
                    // 실패하면 다음 저장 때 다시 올리도록 표시를 되돌린다
                    _isDirty = true;
                    throw;
                }
            }
        }
        finally
        {
            _isSaving = false;
        }
    }

    // 재화 저장/불러오기
    // 업그레이드 레벨 저장/ 불러오기
    void ICurrencyRepository.Save(Currency balance)
    {
        Debug.Log("메모리 저장");
        _data.currencies[balance.Type] = balance.Amount;
        _isDirty = true;

        // 젬 같은 하드 커런시는 바뀌는 즉시 서버에 저장한다 (골드는 자동 저장이 모아서 올린다)
        if (balance.Type == CurrencyType.Gem)
        {
            SaveAsync().Forget();
        }
    }

    Currency ICurrencyRepository.Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    void IUpgradeRepository.Save(Upgrade upgrade)
    {
        _data.upgrades[upgrade.Type] = upgrade.Level;
        _isDirty = true;

        SaveAsync().Forget();
    }

    Upgrade IUpgradeRepository.Load(UpgradeSpec spec)
    {
        // 서버 표의 최대 레벨이 줄었어도 저장된 레벨이 범위를 넘지 않게 맞춘다
        return new Upgrade(spec, Mathf.Clamp(_data.upgrades.GetValueOrDefault(spec.Type), 0, spec.MaxLevel));
    }
}