# 이슈 2. 오늘 보상 받기

- 기준: [issues.md](issues.md) 이슈 2, [prd.md](prd.md) ADR-1, ADR-2, ADR-4, ADR-6, ADR-7
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 루프)

## 시그니처

### `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceSlotState.cs`
```csharp
// 출석 칸 하나의 상태
public enum AttendanceSlotState
{
    Claimed, // 이미 받은 칸
    Ready,   // 오늘 받을 수 있는 칸
    Locked   // 아직 받을 수 없는 칸
}
```

### `Assets/01_Script/Outgame/Attendance/4.Domain/IDateProvider.cs`
```csharp
// 오늘 날짜를 알려 주는 약속
public interface IDateProvider
{
    DateTime Today { get; }
}
```

### `Assets/01_Script/Outgame/Attendance/4.Domain/DeviceDateProvider.cs`
```csharp
// 기기 시계의 오늘 날짜(DateTime.Today)를 돌려주는 구현
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today { get; }  // 읽을 때마다 DateTime.Today (식 본문 프로퍼티)
}
```

### `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs`
```csharp
// 출석 상태와 규칙 판정을 읽기만 하는 약속 (받기는 AttendanceManager.TryClaim으로만 한다)
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }
    bool CanClaim(DateTime today);
    int GetTodayDay(DateTime today);
    AttendanceSlotState GetSlotState(int day, DateTime today);
}
```

### `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs`
```csharp
// 이번 바퀴에서 받은 칸 수와 마지막 수령 날짜를 들고, 오늘 날짜를 받아 수령 규칙을 판정하는 엔티티
public class Attendance : IReadOnlyAttendance
{
    public int ClaimedCount { get; private set; }          // 처음 0
    public DateTime? LastClaimDate { get; private set; }   // 처음 null

    public Attendance();                                    // 받은 적 없는 처음 상태

    public bool CanClaim(DateTime today);                   // 받은 적이 없거나 LastClaimDate < today이면 true
    public int GetTodayDay(DateTime today);                 // 오늘 받을(또는 오늘 받은) 일차 1~7
    public AttendanceSlotState GetSlotState(int day, DateTime today);
    public bool TryClaim(DateTime today);                   // 받을 수 없으면 false, 받으면 칸 수를 올리고 LastClaimDate = today의 날짜
}
```

### `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (이슈 1 파일에 더한다)
```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;  // 이슈 1에서 있음

    private IDateProvider _dateProvider;   // Awake에서 (Instance != this 검사 뒤) DeviceDateProvider를 만들어 든다
    private Attendance _attendance;        // Awake에서 new Attendance()

    public event Action OnAttendanceChanged;       // 수령에 성공할 때마다 한 번, 인자 없음 (ADR-4)

    public IReadOnlyAttendance Attendance { get; }
    public bool CanClaimToday { get; }             // _attendance.CanClaim(_dateProvider.Today)
    public int TodayDay { get; }                   // _attendance.GetTodayDay(_dateProvider.Today)
    public AttendanceSlotState GetSlotState(int day);
    public Currency GetReward(int day);            // 이슈 1에서 있음
    public bool TryClaim();                        // 성공하면 OnAttendanceChanged를 내고 true, 못 받으면 알리지 않고 false
}
```

### `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceRewardUseCase.cs`
```csharp
// 출석 기록을 먼저 바꾸고, 성공했을 때만 보상 재화를 지급하는 유스케이스 (싱글톤을 바로 불러 Play로 확인한다)
public class ClaimAttendanceRewardUseCase
{
    public bool CanExecute();   // AttendanceManager.Instance.CanClaimToday
    public bool Execute();      // CanExecute 재확인 → 오늘 일차 보상 읽기 → AttendanceManager.TryClaim 성공 시에만 CurrencyManager.AddCurrency(보상)
}
```

### `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs`, `UI_AttendanceSlot.cs` (이슈 1 파일에 더한다)
- `UI_AttendancePopup`: `Start`에서 `ClaimButton.onClick`을 `ClaimAttendanceRewardUseCase.Execute`에 연결하고, `OnAttendanceChanged`를 구독해 `ClaimButton.interactable = CanExecute()`로 다시 그린다. `OnDestroy`에서 매니저가 남아 있으면 구독을 해제한다. 이슈 1의 "버튼 비활성으로 두기"는 처음 그리기로 바뀐다.
- `UI_AttendanceSlot`: `Start`에서 `OnAttendanceChanged`를 구독하고 처음 한 번 그린다. `GetSlotState(_day)`가 `Ready`면 `Highlight`, `Claimed`면 `Check`만 켠다. `OnDestroy`에서 해제한다.

### 실패하는 경우
| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance.CanClaim` | `LastClaimDate`가 `today`와 같은 날(이미 받음) | `false` |
| `Attendance.TryClaim` | 이미 오늘 받음(`LastClaimDate == today`) | `false`, `ClaimedCount`와 `LastClaimDate`는 그대로 |
| `Attendance.GetSlotState` | `day`가 1~7 밖 | `ArgumentOutOfRangeException` (매개변수 이름 `day`, `AttendanceRewardTableSO.GetReward`와 같은 방식) |
| `AttendanceManager.TryClaim` | 엔티티가 받기를 거절함 | `false`, 이벤트를 내지 않는다 |
| `ClaimAttendanceRewardUseCase.Execute` | `CanExecute()`가 `false`이거나 `TryClaim()`이 `false` | `false`, 재화를 늘리지 않는다 |

### 이 이슈에서 만들지 않는 것
- `Attendance`의 값을 넣는 생성자와 그 검증(`ClaimedCount` 0~7 밖, 칸과 날짜가 짝이 안 맞는 값) — 이슈 3에서(저장된 기록을 불러올 때 쓴다)
- `IAttendanceRepository`, `PlayerPrefsAttendanceRepository`, 매니저의 저장·불러오기 — 이슈 3에서
- 다음 날 받기, 결석 뒤 이어 받기, 7일차 다음 날의 새 바퀴 — 이슈 3에서 (규칙 코드는 ADR-1대로 `Attendance`에 들어 있어도 이 이슈의 시나리오와 테스트는 D 하루만 다룬다)
- 시계를 뒤로 돌린 경우의 경고 로그 — 이슈 5에서
- 앱 복귀 때 날짜 변경 알림, `RedDot`, 자동 열기 — 이슈 4, 5에서

## 판단해서 정한 것
- `Attendance`는 이 이슈에서 매개변수 없는 생성자만 둔다. 완료 조건의 "D에 1칸째를 받은 출석"은 `TryClaim(D)`로 만든다.
- `TryClaim`은 `LastClaimDate`에 `today.Date`(날짜만)를 넣는다. ADR-1의 "날짜만 씀"을 따른 것이다.
- `GetSlotState`의 범위 밖 `day` 예외는 ADR에 직접 적혀 있지 않고, 같은 폴더의 `AttendanceRewardTableSO.GetReward` 패턴을 따랐다.

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

날짜 D는 테스트의 고정 날짜(예: 2026-01-01)다.

### Attendance
- [x] [경계] `Attendance.ClaimedCount` — 새로 만든 처음 상태이면 0이다
- [x] [경계] `Attendance.LastClaimDate` — 새로 만든 처음 상태이면 null이다
- [x] [정상] `Attendance.CanClaim` — 받은 적이 없는 상태에서 D에 부르면 true다
- [x] [정상] `Attendance.GetTodayDay` — 받은 적이 없는 상태에서 D에 부르면 1이다
- [x] [정상] `Attendance.TryClaim` — 받은 적이 없는 상태에서 D에 부르면 true를 돌려준다
- [x] [정상] `Attendance.TryClaim` — 받은 적이 없는 상태에서 D에 받으면 ClaimedCount가 1이다
- [x] [정상] `Attendance.TryClaim` — 받은 적이 없는 상태에서 D에 받으면 LastClaimDate가 D다
- [x] [예외] `Attendance.TryClaim` — D에 이미 받은 상태에서 D에 다시 부르면 false를 돌려준다
- [x] [예외] `Attendance.TryClaim` — D에 이미 받은 상태에서 D에 다시 부르면 ClaimedCount가 1 그대로다
- [x] [예외] `Attendance.TryClaim` — D에 이미 받은 상태에서 D에 다시 부르면 LastClaimDate가 D 그대로다
- [x] [경계] `Attendance.CanClaim` — D에 이미 받은 상태에서 D에 부르면 false다
- [x] [경계] `Attendance.GetTodayDay` — D에 1칸째를 받은 상태에서 D에 부르면 1이다
- [x] [정상] `Attendance.GetSlotState` — 받은 적이 없는 상태에서 D에 1일차를 부르면 Ready다
- [x] [정상] `Attendance.GetSlotState` — 받은 적이 없는 상태에서 D에 2~7일차를 부르면 모두 Locked다
- [x] [정상] `Attendance.GetSlotState` — D에 1칸째를 받은 상태에서 D에 1일차를 부르면 Claimed다
- [x] [정상] `Attendance.GetSlotState` — D에 1칸째를 받은 상태에서 D에 2~7일차를 부르면 모두 Locked다
- [x] [예외] `Attendance.GetSlotState` — day가 0이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] `Attendance.GetSlotState` — day가 8이면 ArgumentOutOfRangeException을 던진다

## 완료 조건 대조

| 완료 조건(EditMode) | 시나리오 |
| --- | --- |
| Given 받은 적이 없는 출석이 있을 때, When D에 `CanClaim`과 `GetTodayDay`를 부르면, Then true와 1이다. | `Attendance.CanClaim` [정상] 받은 적 없음 D → true / `Attendance.GetTodayDay` [정상] 받은 적 없음 D → 1 |
| Given 받은 적이 없는 출석이 있을 때, When D에 `TryClaim`을 부르면, Then true를 돌려주고 받은 칸은 1, 마지막 수령 날짜는 D다. | `TryClaim` [정상] true / [정상] ClaimedCount 1 / [정상] LastClaimDate D |
| Given D에 이미 받은 출석이 있을 때, When D에 다시 `TryClaim`을 부르면, Then false를 돌려주고 상태가 바뀌지 않는다. | `TryClaim` [예외] false / [예외] ClaimedCount 1 그대로 / [예외] LastClaimDate D 그대로 |
| Given 받은 적이 없는 출석이 있을 때, When D에 1~7일차의 `GetSlotState`를 부르면, Then 1일차는 `Ready`, 2~7일차는 `Locked`다. | `GetSlotState` [정상] 1일차 Ready / [정상] 2~7일차 Locked |
| Given D에 1칸째를 받은 출석이 있을 때, When D에 1~7일차의 `GetSlotState`를 부르면, Then 1일차는 `Claimed`, 2~7일차는 `Locked`다. | `GetSlotState` [정상] 1일차 Claimed / [정상] 2~7일차 Locked |

완료 조건 없음(시그니처의 실패하는 경우에서 나옴): `Attendance.ClaimedCount`·`LastClaimDate` 처음 상태 2개, `CanClaim` D에 이미 받음 false, `GetTodayDay` D에 받은 뒤 1, `GetSlotState` day 0·8 예외 2개. `AttendanceManager`, `ClaimAttendanceRewardUseCase`, UI는 싱글톤·MonoBehaviour에 기대므로 시나리오로 만들지 않고 Play로 확인한다.

## Play로 확인

issues.md 이슈 2에서 옮겨 온 것이다. 구현 뒤 Play 모드에서 확인한다.

- [ ] Given 처음 재생한 상태에서, When 출석 창을 열면, Then 1일차 칸에 `Highlight`가 켜지고 `ClaimButton`이 활성이다.
- [ ] Given 1일차가 강조된 창에서, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고 1일차 칸이 `Check`로 바뀐다. `Highlight`는 꺼지고 `ClaimButton`은 비활성이 되며, 창은 열린 채로 남는다.
- [ ] Given 1일차가 강조된 창에서, When `ClaimButton`을 빠르게 여러 번 누르면, Then 젬은 10만 는다(수령 순서 확인: 출석 기록을 바꾸지 못한 수령은 재화를 늘리지 않는다).
- [ ] Given 오늘 받은 상태에서, When 창을 닫았다가 다시 열면, Then 1일차는 `Check`, `ClaimButton`은 비활성 그대로다.

## 자율 루프 STOP

- 2026-12-08 [커밋] 이번 이슈 밖의 변경: docs/harness-flow.excalidraw (사전 점검 때는 없던 파일이라 커밋하지 않고 멈춤). 시나리오·Red·Green·검증·Refactor는 모두 OK(EditMode 67개 통과)이고 변경은 커밋하지 않은 채 남아 있다.
