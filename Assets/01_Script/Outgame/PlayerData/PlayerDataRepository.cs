
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player");

        if (response.IsSuccess)
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
        }
        else
        {
            throw new Exception("서버 데이터 로드에 실패했습니다.");
            // _data = new PlayerData();
        }
    }

    public async UniTask SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        Debug.Log(json);
        ServerResponse response = await ServerApi.PostAsync("/player", json);
        if (response.IsSuccess)
        {
            _data = JsonUtility.FromJson<PlayerData>(response.Body);
        }
        else
        {
            throw new Exception("서버 데이터 저장에 실패했습니다");
        }
    }
    // 재화 저장/불러오기
    // 업그레이드 레벨 저장/ 불러오기
    void ICurrencyRepository.Save(Currency balance)
    {
        Debug.Log("저장");
        _data.currencies[balance.Type] = balance.Amount;
    }

    Currency ICurrencyRepository.Load(CurrencyType type)
    {
        Debug.Log("로드");
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    void IUpgradeRepository.Save(Upgrade upgrade)
    {
        Debug.Log("저장");
        _data.upgrades[upgrade.Type] = upgrade.Level;

        SaveAsync().Forget();
    }

    Upgrade IUpgradeRepository.Load(UpgradeSpec spec)
    {
        return new Upgrade(spec, _data.upgrades.GetValueOrDefault(spec.Type));
    }
}