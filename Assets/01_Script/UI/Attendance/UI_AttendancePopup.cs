using UnityEngine;
using UnityEngine.UI;

// 출석 창: 열고 닫으며, 시작할 때 켜져 있는 연출을 끈다
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject _confetti;

    // 창을 켠다 (처음 켜질 때 Start가 돈다)
    public void Open()
    {
        // 창 오브젝트를 켠다
        gameObject.SetActive(true);
    }

    // Confetti를 끄고, 수령 버튼을 비활성으로 두고, 닫기 버튼을 구독한다
    private void Start()
    {
        // 받기 연출은 이슈 2에서 쓰므로 꺼 둔다
        _confetti.SetActive(false);

        // 수령은 이슈 2에서 연결하므로 버튼을 비활성으로 둔다
        _claimButton.interactable = false;

        // 닫기 버튼을 누르면 창을 끄도록 연결한다
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    // 창을 끈다
    private void OnCloseButtonClicked()
    {
        // 창 오브젝트를 끈다
        gameObject.SetActive(false);
    }
}
