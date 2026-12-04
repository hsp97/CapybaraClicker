using TMPro;
using UnityEngine;

// CurrencyManager의 재화 변경 이벤트를 구독해 골드와 젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 이벤트를 구독한다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 처음 값을 한 번 그린다
        Refresh(CurrencyType.Gold);
        Refresh(CurrencyType.Gem);
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 사라졌으면 구독 해제를 건너뛴다
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        // 재화 변경 이벤트 구독을 해제한다
        CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
    }

    // 현재 재화 값을 텍스트에 반영한다
    private void Refresh(CurrencyType type)
    {
        // 바뀐 종류에 맞는 텍스트를 고른다.
        TextMeshProUGUI text = type == CurrencyType.Gold ? _goldText : _gemText;

        // 1.50K 같은 줄임 형식으로 잔액을 넣는다.
        text.text = CurrencyManager.Instance.Get(type).ToFormattedString();
    }
}
