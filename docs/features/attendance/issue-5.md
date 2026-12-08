# 이슈 5. 앱 복귀 때 날짜 변경 반영과 시계 역행 경고

- 기준: [issues.md](issues.md) 이슈 5, [prd.md](prd.md) ADR-1, ADR-7
- 상태: 구현 뒤에 정리한 문서(코드 `595ee17`에 맞춤). 자율 루프를 거치지 않았다.

## 시그니처

### `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs`
- 새 멤버는 없다. `CanClaim(today)`가 `LastClaimDate < today`일 때만 true라서 시계를 되돌린 날(D-1)에는 받을 수 없고, `TryClaim`은 상태를 바꾸지 않고 false를 돌려준다(이슈 2 코드로 이미 성립).

### `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs`
```csharp
private DateTime _lastCheckedDate;                       // Awake에서 오늘로 채운다
private void OnApplicationFocus(bool hasFocus);          // 돌아왔고 날짜가 _lastCheckedDate와 다르면 기록하고, 시계 역행을 확인한 뒤 OnAttendanceChanged를 한 번 낸다
private void WarnIfClockRolledBack(DateTime today);      // LastClaimDate가 today보다 뒤이면 Debug.LogWarning 한 줄 (안내 화면 없음)
// Load(string email)도 불러온 뒤 WarnIfClockRolledBack을 부른다
```

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`(더했다). 날짜 D는 고정 날짜다.

- [x] [이미 동작] [경계] `Attendance.CanClaim` — D에 받은 상태에서 D-1에 부르면 false다
- [x] [이미 동작] [경계] `Attendance.TryClaim` — D에 받은 상태에서 D-1에 부르면 false를 돌려주고 상태가 바뀌지 않는다

`OnApplicationFocus`와 경고 로그는 MonoBehaviour와 `Debug`에 기대므로 테스트로 만들지 않고 Play로 확인한다.

## Play로 확인

기기 날짜를 바꾸는 대신 날짜 제공자를 교체하고 `OnApplicationFocus(true)`를 직접 불러 확인했다. 실제 앱 전환은 확인하지 않았다.

- [x] Given 오늘 받은 상태로 게임을 켜 둔 채, When 날짜가 다음 날로 바뀐 뒤 앱으로 돌아오면, Then `RedDot`이 켜지고 열려 있던 창은 다음 칸이 `Ready`, `ClaimButton`이 활성이 된다(이벤트 한 번).
- [x] Given 게임을 켜 둔 채, When 날짜가 그대로인 채 돌아오면, Then 이벤트가 나지 않고 `RedDot`과 창이 그대로다.
- [x] Given 앱 복귀로 날짜가 바뀌었을 때, When 화면을 보면, Then 창이 저절로 열리지 않는다(자동 열기는 GameScene 진입 때뿐).
- [x] Given 오늘 받은 상태에서, When 날짜가 하루 전이 되어 돌아오면, Then `ClaimButton`은 비활성이고 Console에 경고 로그가 한 줄 남는다.
