using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    // 서버에서 받은 업그레이드 기획 값 (못 받았으면 null)
    public IReadOnlyList<UpgradeSpec> UpgradeSpecs { get; private set; }

    private const int AutoSaveInterval = 3;
    private bool _isAutoSaving = false;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 원격 저장 방식을 고른다 (한쪽만 켠다)
        IPlayerDataSource source = new SupabasePlayerDataSource(AccountManager.Instance.Connect);
        // IPlayerDataSource source = new ServerPlayerDataSource(AccountManager.Instance.AccessToken);
        _repository = new PlayerDataRepository(source);
        await _repository.LoadAsync();

        // 업그레이드 기획 값을 받는다. 실패하면 UpgradeManager가 기본 에셋을 쓴다
        try
        {
            // IUpgradeSpecSource specSource = new SupabaseUpgradeSpecSource(AccountManager.Instance.Connect);
            IUpgradeSpecSource specSource = new ServerUpgradeSpecSource(AccountManager.Instance.AccessToken);
            UpgradeSpecs = await specSource.LoadAsync();
        }
        catch (Exception e)
        {
            UpgradeSpecs = null;
            Debug.LogWarning($"업그레이드 기획 값을 받지 못해 기본 값을 씁니다: {e.Message}");
        }

        // 로드에 성공했을 때 한 번만 자동 저장을 시작한다
        if (!_isAutoSaving)
        {
            _isAutoSaving = true;
            AutoSaveLoop().Forget();
        }
    }

    private async UniTaskVoid AutoSaveLoop()
    {
        while (this != null)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(AutoSaveInterval), ignoreTimeScale: true);

            try
            {
                await _repository.SaveAsync();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"자동 저장 실패: {e.Message}");
            }
        }
    }
}