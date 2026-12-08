using UnityEngine;
using UnityEngine.UI;

// 출석 창: 열고 닫으며, 시작할 때 켜져 있는 연출을 끈다
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject _confetti;

    private ClaimAttendanceRewardUseCase _claimUseCase;

    // 창을 켠다 (처음 켜질 때 Start가 돈다)
    public void Open()
    {
        // 창 오브젝트를 켠다
        gameObject.SetActive(true);
    }

    // Confetti를 끄고, 수령 버튼과 출석 변경 이벤트를 연결해 처음 한 번 그리고, 닫기 버튼을 연결한다
    private void Start()
    {
        // 받기 연출은 이슈 2에서 쓰므로 꺼 둔다
        _confetti.SetActive(false);

        // 수령 버튼을 누르면 유스케이스를 실행하도록 연결한다
        _claimUseCase = new ClaimAttendanceRewardUseCase();
        _claimButton.onClick.AddListener(OnClaimButtonClicked);

        // 출석 변경 이벤트를 구독하고 처음 한 번 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh();

        // 닫기 버튼을 누르면 창을 끄도록 연결한다
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    // 창을 끈다
    private void OnCloseButtonClicked()
    {
        // 창 오브젝트를 끈다
        gameObject.SetActive(false);
    }

    // 수령 버튼을 누르면 유스케이스를 실행한다
    private void OnClaimButtonClicked()
    {
        // 받기는 유스케이스에 맡긴다
        _claimUseCase.Execute();
    }

    // 수령 버튼이 눌릴 수 있는지 다시 그린다
    private void Refresh()
    {
        // 오늘 받을 수 있을 때만 버튼을 켠다
        _claimButton.interactable = _claimUseCase.CanExecute();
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
