# 이슈 4. 받을 보상이 있으면 창 자동 열기와 `RedDot`

- 기준: [issues.md](issues.md) 이슈 4, [prd.md](prd.md) ADR-7
- 상태: 구현 뒤에 정리한 문서(코드 `5a71a15`에 맞춤). 자율 루프를 거치지 않았다.

## 시그니처

### `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` (이슈 1·3 파일에 더했다)
```csharp
// HUD의 출석 버튼: 누르면 출석 창을 열고, 받을 보상이 있으면 RedDot을 켜고 처음 들어올 때 창을 자동으로 연다
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;      // 이슈 4에서 더함: HUD 프리팹의 AttendanceButton/RedDot

    private void Start();        // 기록 불러오기(이슈 3) → 클릭 구독 → OnAttendanceChanged 구독 → Refresh → CanClaimToday면 _popup.Open()
    private void Refresh();      // _redDot.SetActive(AttendanceManager.Instance.CanClaimToday)
    private void OnDestroy();    // 매니저가 남아 있으면 구독 해제
}
```
- 자동 열기는 `Start`에서 한 번뿐이다. 닫은 뒤에는 다시 들어오기 전까지 저절로 열리지 않는다.

## 테스트 시나리오

EditMode 테스트 없음. 판정은 이슈 2의 `CanClaim` 테스트가 맡고, 이 이슈는 싱글톤과 MonoBehaviour에 기대는 화면 동작이라 Play로 확인한다(ADR-4, ADR-7).

## Play로 확인

- [x] Given 오늘 아직 받지 않은 계정으로, When 로그인해 GameScene에 들어가면, Then 출석 창이 자동으로 열리고 `RedDot`이 켜져 있다.
- [x] Given 오늘 이미 받은 계정으로, When 로그인해 GameScene에 들어가면, Then 출석 창이 열리지 않고 `RedDot`이 꺼져 있다.
- [x] Given 자동으로 열린 창에서, When `ClaimButton`을 누르면, Then `RedDot`이 바로 꺼진다.
- [x] Given 자동으로 열린 창에서, When `CloseButton`을 누르면, Then 창이 닫히고 다시 들어오기 전까지 저절로 열리지 않는다.

## 연결

- HUD 프리팹(`Assets/02_Prefab/UI/HUD.prefab`)의 `UI_AttendanceButton._redDot`에 자식 `RedDot`을 연결했다.
