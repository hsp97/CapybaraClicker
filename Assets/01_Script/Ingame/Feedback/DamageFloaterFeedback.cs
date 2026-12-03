using UnityEngine;
using UnityEngine.Pool;

// 맞은 자리 근처에 랜덤한 오프셋을 더해 대미지 숫자를 띄우는 피드백. 플로터는 풀에서 꺼내 쓰고 돌려놓는다.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("대미지 숫자")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋 (맞은 자리 기준, unit)")]
    [SerializeField] private Vector2 _offsetMin = new Vector2(-0.3f, -0.1f);
    [SerializeField] private Vector2 _offsetMax = new Vector2(0.3f, 0.3f);

    [Header("풀")]
    [SerializeField] private int _poolDefaultCapacity = 10;
    [SerializeField] private int _poolMaxSize = 50;

    private ObjectPool<DamageFloater> _pool;

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 오류로 알린다
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹 칸이 비어 있습니다.", this);
            return;
        }

        // 꺼낼 때 켜고, 돌려놓을 때 끄고, 넘치면 지우는 풀을 만든다
        _pool = new ObjectPool<DamageFloater>(
            () => Instantiate(_damageFloaterPrefab),
            floater => floater.gameObject.SetActive(true),
            floater => floater.gameObject.SetActive(false),
            floater => Destroy(floater.gameObject),
            true,
            _poolDefaultCapacity,
            _poolMaxSize);
    }

    private void OnDestroy()
    {
        // 풀에 쉬고 있는 플로터를 모두 지운다
        _pool?.Clear();
    }

    public void Play(ClickInfo info)
    {
        // 풀이 없으면 오류로 알린다
        if (_pool == null)
        {
            Debug.LogError("DamageFloaterFeedback: 띄울 DamageFloater 프리팹이 없습니다.", this);
            return;
        }

        // 맞은 자리에 랜덤한 오프셋을 더한다
        Vector2 offset = new Vector2(Random.Range(_offsetMin.x, _offsetMax.x), Random.Range(_offsetMin.y, _offsetMax.y));
        ClickInfo floaterInfo = new ClickInfo(info.Damage, info.HitPosition + offset, info.ClickType);

        // 풀에서 대미지 숫자를 꺼내 띄우고, 끝나면 풀로 돌려놓는다
        DamageFloater floater = _pool.Get();
        floater.Show(floaterInfo, _pool.Release);
    }
}
