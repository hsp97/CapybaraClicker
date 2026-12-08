using TMPro;
using UnityEngine;
using UnityEngine.UI;

// FeverManager의 변경 이벤트를 구독해 피버 게이지와 퍼센트를 갱신하는 UI
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _percent;
    [SerializeField] private GameObject _banner;

    private void Start()
    {
        // 피버 변경 이벤트를 구독한다
        FeverManager.Instance.OnFeverChanged += Refresh;

        // 배너를 끄고 처음 값을 한 번 그린다
        _banner.SetActive(false);
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 사라졌으면 구독 해제를 건너뛴다
        if (FeverManager.Instance == null)
        {
            return;
        }

        // 피버 변경 이벤트 구독을 해제한다
        FeverManager.Instance.OnFeverChanged -= Refresh;
    }

    // 현재 게이지 비율을 채움과 퍼센트 글자에 반영한다
    private void Refresh()
    {
        // 게이지 비율을 읽어 채움 이미지에 넣는다
        float ratio = FeverManager.Instance.Current.GaugeRatio;
        _fill.fillAmount = ratio;

        // 버림한 퍼센트를 글자에 넣는다
        _percent.text = $"{Mathf.FloorToInt(ratio * 100)}%";
    }
}
