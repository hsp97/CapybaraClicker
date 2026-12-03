using TMPro;
using UnityEngine;

// GameManager의 재화 변경 이벤트를 구독해 골드와 젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 이벤트를 구독한다
        GameManager.Instance.OnCurrencyChanged += Refresh;

        // 처음 값을 한 번 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 사라졌으면 구독 해제를 건너뛴다
        if (GameManager.Instance == null)
        {
            return;
        }

        // 재화 변경 이벤트 구독을 해제한다
        GameManager.Instance.OnCurrencyChanged -= Refresh;
    }

    // 현재 재화 값을 텍스트에 반영한다
    private void Refresh()
    {
        _goldText.text = GameManager.Instance.Gold.ToFormattedString();
        _gemText.text = GameManager.Instance.Gem.ToFormattedString();
    }
}
