using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼: 누르면 출석 창을 열고, 받을 보상이 있으면 RedDot을 켜고 처음 들어올 때 창을 자동으로 연다
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    // 출석 기록을 불러오고, 버튼 클릭과 출석 변경 이벤트를 구독하고, 처음 상태를 그린 뒤 받을 보상이 있으면 창을 연다
    private void Start()
    {
        // 로그인한 계정의 출석 기록을 먼저 불러온다
        new LoadAttendanceUseCase().Execute();

        // 누르면 출석 창을 열도록 연결한다
        _button.onClick.AddListener(OnButtonClicked);

        // 출석 변경 이벤트를 구독하고 RedDot을 처음 한 번 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh();

        // 오늘 받을 보상이 있으면 GameScene에 들어올 때 창을 자동으로 연다
        if (AttendanceManager.Instance.CanClaimToday)
        {
            _popup.Open();
        }
    }

    // 출석 창을 연다
    private void OnButtonClicked()
    {
        // 창을 켠다
        _popup.Open();
    }

    // 받을 보상이 있을 때만 RedDot을 켠다
    private void Refresh()
    {
        // 오늘 받을 수 있는지에 맞춰 RedDot을 켜고 끈다
        _redDot.SetActive(AttendanceManager.Instance.CanClaimToday);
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
