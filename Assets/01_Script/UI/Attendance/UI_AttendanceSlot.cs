using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 한 칸: 일차, 보상 수량, 재화 아이콘을 그린다
public class UI_AttendanceSlot : MonoBehaviour
{
    private const string DayTextFormat = "{0}일차";

    [SerializeField] private int _day;
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject[] _effects;

    // 연출을 끄고, 일차를 적고, 칸 상태를 구독해 처음 한 번 그린다 (보상 글자와 아이콘은 표를 받은 뒤 Refresh에서 그린다)
    private void Start()
    {
        // 연출을 모두 끈다
        foreach (GameObject effect in _effects)
        {
            effect.SetActive(false);
        }

        // 일차를 "N일차"로 적는다
        _dayText.text = string.Format(DayTextFormat, _day);

        // 출석 변경 이벤트를 구독하고 칸 상태를 처음 한 번 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh();
    }

    // 칸 상태에 맞게 Highlight와 Check를 켜고 끈다
    private void Refresh()
    {
        // 보상 표를 받았으면 이 칸의 보상을 수량 글자와 재화 아이콘으로 그린다
        if (AttendanceManager.Instance.IsRewardTableLoaded)
        {
            Currency reward = AttendanceManager.Instance.GetReward(_day);
            _amountText.text = reward.ToFormattedString();
            _coinImage.sprite = reward.Type == CurrencyType.Gold ? _goldSprite : _gemSprite;
        }

        // Ready면 Highlight, Claimed면 Check만 켠다
        AttendanceSlotState state = AttendanceManager.Instance.GetSlotState(_day);
        _highlight.SetActive(state == AttendanceSlotState.Ready);
        _check.SetActive(state == AttendanceSlotState.Claimed);
    }

    // OnAttendanceChanged 구독을 해제한다
    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }
}
