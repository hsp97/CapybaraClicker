using UnityEngine;

// 맞은 자리 근처에 랜덤한 오프셋을 더해 대미지 숫자를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("대미지 숫자")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋 (맞은 자리 기준, unit)")]
    [SerializeField] private Vector2 _offsetMin = new Vector2(-0.3f, -0.1f);
    [SerializeField] private Vector2 _offsetMax = new Vector2(0.3f, 0.3f);

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 오류로 알린다
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo info)
    {
        // 프리팹이 없으면 오류로 알린다
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: 띄울 DamageFloater 프리팹이 없습니다.", this);
            return;
        }

        // 맞은 자리에 랜덤한 오프셋을 더한다
        Vector2 offset = new Vector2(Random.Range(_offsetMin.x, _offsetMax.x), Random.Range(_offsetMin.y, _offsetMax.y));
        ClickInfo floaterInfo = new ClickInfo(info.Damage, info.HitPosition + offset, info.ClickType);

        // 대미지 숫자를 만들어 띄운다
        DamageFloater floater = Instantiate(_damageFloaterPrefab);
        floater.Show(floaterInfo);
    }
}
