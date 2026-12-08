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

    // 연출·Highlight·Check를 끄고, 보상 표로 글자와 아이콘을 그린다
    private void Start()
    {
        // 칸 상태 표시는 이슈 2에서 쓰므로 연출, Highlight, Check를 모두 끈다
        foreach (GameObject effect in _effects)
        {
            effect.SetActive(false);
        }

        _highlight.SetActive(false);
        _check.SetActive(false);

        // 일차를 "N일차"로 적는다
        _dayText.text = string.Format(DayTextFormat, _day);

        // 보상 표에서 이 칸의 보상을 읽어 수량을 게임 공통 형식으로 적는다
        Currency reward = AttendanceManager.Instance.GetReward(_day);
        _amountText.text = reward.ToFormattedString();

        // 재화 종류에 맞는 아이콘을 넣는다
        _coinImage.sprite = reward.Type == CurrencyType.Gold ? _goldSprite : _gemSprite;
    }
}
