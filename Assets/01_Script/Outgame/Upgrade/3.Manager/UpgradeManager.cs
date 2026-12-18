using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 다섯 종류의 레벨을 들고 올리고 저장하고, 바뀌면 이벤트로 알리는 매니저
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();
    private IUpgradeRepository _repository;

    // 레벨이 오를 때마다 오른 종류를 담아 한 번 호출되는 이벤트
    public event Action<UpgradeType> OnUpgradeChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 파괴될 인스턴스는 만들지 않는다
        if (Instance != this)
        {
            return;
        }

        // 테이블의 줄마다 저장된 레벨의 Upgrade를 만든다
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeManager에 UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 로그인한 이메일이 있으면 그 계정의 저장소를 만들고, 없으면 경고를 남긴다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 업그레이드를 불러오지 않고 LoginScene을 엽니다.");
        }
        else
        {
            // 통합 저장소
            _repository = PlayerDataManager.Instance.UpgradeRepository;
        }

        // 서버에서 받은 표를 우선 쓰고, 없으면 에셋을 쓴다
        IReadOnlyList<UpgradeSpec> specs = PlayerDataManager.Instance != null && PlayerDataManager.Instance.UpgradeSpecs != null
            ? PlayerDataManager.Instance.UpgradeSpecs
            : _specTable.Specs;

        foreach (UpgradeSpec spec in specs)
        {
            // 같은 종류가 두 번 나오면 겹친 것으로 알린다
            if (_upgrades.ContainsKey(spec.Type))
            {
                throw new InvalidOperationException($"업그레이드 테이블에 {spec.Type}이(가) 겹쳐 있습니다.");
            }

            // 저장소가 없으면 레벨 0으로 채워 둔다
            _upgrades.Add(spec.Type, _repository != null ? _repository.Load(spec) : new Upgrade(spec));
        }

        // 다섯 종류가 모두 있는지 확인하고 빠진 것을 알린다
        List<UpgradeType> missing = Enum.GetValues(typeof(UpgradeType)).Cast<UpgradeType>()
            .Where(type => !_upgrades.ContainsKey(type))
            .ToList();
        if (missing.Count > 0)
        {
            throw new InvalidOperationException($"업그레이드 테이블에 {string.Join(", ", missing)}이(가) 빠져 있습니다.");
        }

        // 로그인하지 않았으면 로그인 씬으로 돌아간다 (다른 매니저가 이미 열기 시작했으면 다시 열지 않는다)
        if (_repository == null && !SceneManager.GetSceneByName(LoginSceneName).IsValid())
        {
            SceneManager.LoadScene(LoginSceneName);
        }
    }

    // 클릭 파워: 귤 간식은 더하고 온천 힐링·황금 카피바라는 퍼센트로 곱한다 (저장하지 않고 읽을 때마다 계산한다)
    public double ClickPower => (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 자동 파워: 오리 친구는 더하고 카피바라 모자·황금 카피바라는 퍼센트로 곱한다
    public double AutoPower => (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 종류로 Upgrade를 돌려준다
    public IReadOnlyUpgrade Get(UpgradeType type) => _upgrades[type];

    // 그 종류의 레벨을 하나 올린다. 최대 레벨이면 false
    public bool TryLevelUp(UpgradeType type)
    {
        // 올리지 못했으면 알리지 않는다
        if (!_upgrades[type].TryLevelUp())
        {
            return false;
        }

        // 바뀐 레벨을 저장한다
        _repository.Save(_upgrades[type]);

        // 구독자에게 업그레이드 변경을 알린다
        OnUpgradeChanged?.Invoke(type);
        return true;
    }
}
