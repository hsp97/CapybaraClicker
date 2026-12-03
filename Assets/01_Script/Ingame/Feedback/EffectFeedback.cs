using DG.Tweening;
using UnityEngine;
using UnityEngine.Pool;

// 손 클릭으로 맞은 자리에 파티클 이펙트를 재생하는 피드백. 이펙트는 풀에서 꺼내 쓰고 끝나면 돌려놓는다.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트")]
    [SerializeField] private GameObject _effectPrefab;
    [SerializeField] private float _effectScale = 1f;
    [Tooltip("맞은 자리에서 아래로 내릴 거리(화면 픽셀).")]
    [SerializeField] private float _offsetDownPixels = 20f;

    [Header("2D 화면 맞추기")]
    [Tooltip("파티클 렌더러의 Order in Layer에 더할 값. 카피바라(10)보다 앞에 그리려면 그보다 크게 둔다.")]
    [SerializeField] private int _sortingOrder = 20;
    [Tooltip("생성할 때 적용할 회전. 바닥에 누운 3D 이펙트는 X를 -90으로 두면 카메라를 바라본다.")]
    [SerializeField] private Vector3 _rotation = new Vector3(-90f, 0f, 0f);

    [Header("풀")]
    [SerializeField] private int _poolDefaultCapacity = 5;
    [SerializeField] private int _poolMaxSize = 20;

    private ObjectPool<GameObject> _pool;
    private float _lifetime;

    private void Awake()
    {
        // 이펙트 칸이 비어 있으면 오류로 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError("EffectFeedback: 이펙트 프리팹 칸이 비어 있습니다.", this);
            return;
        }

        // 프리팹의 모든 파티클 중 가장 늦게 끝나는 시간을 구한다
        foreach (ParticleSystem particle in _effectPrefab.GetComponentsInChildren<ParticleSystem>())
        {
            ParticleSystem.MainModule main = particle.main;
            _lifetime = Mathf.Max(_lifetime, main.duration + main.startLifetime.constantMax);
        }

        // 파티클이 없으면 오류로 알린다
        if (_lifetime <= 0f)
        {
            Debug.LogError("EffectFeedback: 이펙트 프리팹에 ParticleSystem이 없습니다.", this);
        }

        // 꺼낼 때 켜고, 돌려놓을 때 끄고, 넘치면 지우는 풀을 만든다
        _pool = new ObjectPool<GameObject>(
            CreateEffect,
            effect => effect.SetActive(true),
            effect => effect.SetActive(false),
            effect => Destroy(effect),
            true,
            _poolDefaultCapacity,
            _poolMaxSize);
    }

    private void OnDestroy()
    {
        // 풀에 쉬고 있는 이펙트를 모두 지운다
        _pool?.Clear();
    }

    public void Play(ClickInfo info)
    {
        // 손 클릭일 때만 재생한다
        if (info.ClickType != ClickType.Manual)
        {
            return;
        }

        // 풀이 없으면 오류로 알린다
        if (_pool == null)
        {
            Debug.LogError("EffectFeedback: 재생할 이펙트 프리팹이 없습니다.", this);
            return;
        }

        // 화면 픽셀 거리를 월드 거리로 바꿔 맞은 자리보다 그만큼 아래에 둔다
        Camera mainCamera = Camera.main;
        float offsetDown = mainCamera != null ? _offsetDownPixels * mainCamera.orthographicSize * 2f / Screen.height : 0f;
        Vector3 position = new Vector3(info.HitPosition.x, info.HitPosition.y - offsetDown, _effectPrefab.transform.position.z);

        // 풀에서 이펙트를 꺼내 자리를 잡는다
        GameObject effect = _pool.Get();
        effect.transform.SetPositionAndRotation(position, Quaternion.Euler(_rotation));

        // 남은 파티클을 지우고 자식까지 처음부터 재생한다
        ParticleSystem[] particles = effect.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem particle in particles)
        {
            particle.Clear();
            particle.Play();
        }

        // 다 끝나면 풀로 돌려놓는다. 이펙트가 먼저 지워지면 예약도 함께 끊긴다
        DOVirtual.DelayedCall(_lifetime, () => _pool.Release(effect)).SetLink(effect);
    }

    // 풀에 새 이펙트를 하나 만든다
    private GameObject CreateEffect()
    {
        // 프리팹을 만들고 크기를 맞춘다
        GameObject effect = Instantiate(_effectPrefab);
        effect.transform.localScale = _effectPrefab.transform.localScale * _effectScale;

        // 파티클끼리의 앞뒤 순서는 지키면서 카피바라보다 앞에 그린다. 재사용 때 다시 더하지 않도록 만들 때 한 번만 한다
        foreach (ParticleSystemRenderer particleRenderer in effect.GetComponentsInChildren<ParticleSystemRenderer>())
        {
            particleRenderer.sortingOrder += _sortingOrder;
        }

        return effect;
    }
}
