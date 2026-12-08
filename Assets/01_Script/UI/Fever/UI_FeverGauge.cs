using TMPro;
using UnityEngine;
using UnityEngine.UI;

// FeverManager의 변경 이벤트를 구독해 피버 게이지와 퍼센트를 갱신하는 UI
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _percent;
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;

    private void Start()
    {
        // 피버 변경 이벤트를 구독한다
        FeverManager.Instance.OnFeverChanged += Refresh;

        // 처음 값을 한 번 그린다(배너 켜고 끄기도 Refresh가 맡는다)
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
        // 피버 중이면 가득 찬 피버 표시를 하고 배너를 켠다
        IReadOnlyFever fever = FeverManager.Instance.Current;
        if (fever.IsFever)
        {
            _fill.fillAmount = 1f;
            _fill.sprite = _feverFillSprite;
            _percent.text = "FEVER";
            _banner.SetActive(true);
            return;
        }

        // 아니면 배너를 끄고 평소 스프라이트로 게이지 비율을 넣는다
        _banner.SetActive(false);
        _fill.sprite = _normalFillSprite;
        float ratio = fever.GaugeRatio;
        _fill.fillAmount = ratio;

        // 버림한 퍼센트를 글자에 넣는다
        _percent.text = $"{Mathf.FloorToInt(ratio * 100)}%";
    }
}
