using UnityEngine;

// 맞은 자리에 지정한 파티클 이펙트를 만들어 재생하고, 끝나면 지우는 피드백
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트")]
    [SerializeField] private GameObject _effectPrefab;
    [SerializeField] private float _effectScale = 1f;

    [Header("2D 화면 맞추기")]
    [Tooltip("파티클 렌더러의 Order in Layer에 더할 값. 카피바라(10)보다 앞에 그리려면 그보다 크게 둔다.")]
    [SerializeField] private int _sortingOrder = 20;
    [Tooltip("생성할 때 적용할 회전. 바닥에 누운 3D 이펙트는 X를 -90으로 두면 카메라를 바라본다.")]
    [SerializeField] private Vector3 _rotation = new Vector3(-90f, 0f, 0f);

    private void Awake()
    {
        // 이펙트 칸이 비어 있으면 오류로 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError("EffectFeedback: 이펙트 프리팹 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo info)
    {
        // 이펙트가 없으면 오류로 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError("EffectFeedback: 재생할 이펙트 프리팹이 없습니다.", this);
            return;
        }

        // 맞은 자리에 정한 회전으로 이펙트를 만든다
        Vector3 position = new Vector3(info.HitPosition.x, info.HitPosition.y, _effectPrefab.transform.position.z);
        GameObject effect = Instantiate(_effectPrefab, position, Quaternion.Euler(_rotation));
        effect.transform.localScale = _effectPrefab.transform.localScale * _effectScale;

        // 파티클끼리의 앞뒤 순서는 지키면서 카피바라보다 앞에 그린다
        foreach (ParticleSystemRenderer particleRenderer in effect.GetComponentsInChildren<ParticleSystemRenderer>())
        {
            particleRenderer.sortingOrder += _sortingOrder;
        }

        // 자식까지 모든 파티클을 재생하고 가장 늦게 끝나는 시간을 구한다
        float lifetime = 0f;
        foreach (ParticleSystem particle in effect.GetComponentsInChildren<ParticleSystem>())
        {
            particle.Play();
            ParticleSystem.MainModule main = particle.main;
            lifetime = Mathf.Max(lifetime, main.duration + main.startLifetime.constantMax);
        }

        // 파티클이 없으면 오류로 알리고, 있으면 다 끝난 뒤 지운다
        if (lifetime <= 0f)
        {
            Debug.LogError("EffectFeedback: 이펙트 프리팹에 ParticleSystem이 없습니다.", this);
        }

        Destroy(effect, lifetime);
    }
}
