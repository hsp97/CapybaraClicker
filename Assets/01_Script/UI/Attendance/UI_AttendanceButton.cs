using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼: 누르면 출석 창을 연다
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    // 출석 기록을 불러오고 버튼 클릭을 구독한다
    private void Start()
    {
        // 로그인한 계정의 출석 기록을 먼저 불러온다
        new LoadAttendanceUseCase().Execute();

        // 누르면 출석 창을 열도록 연결한다
        _button.onClick.AddListener(OnButtonClicked);
    }

    // 출석 창을 연다
    private void OnButtonClicked()
    {
        // 창을 켠다
        _popup.Open();
    }
}
