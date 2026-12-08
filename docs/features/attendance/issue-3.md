# 이슈 3. 출석 기록을 계정별로 저장하고 다음 날 이어 받기

- 기준: [issues.md](issues.md) 이슈 3, [prd.md](prd.md) ADR-1, ADR-5, ADR-6
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 루프)

## 시그니처

### `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` (이슈 2 파일에 더한다)
```csharp
public class Attendance : IReadOnlyAttendance
{
    public int ClaimedCount { get; private set; }          // 이슈 2에서 있음
    public DateTime? LastClaimDate { get; private set; }   // 이슈 2에서 있음

    public Attendance();                                    // 이슈 2에서 있음: 받은 적 없는 처음 상태

    // 저장된 값으로 만든다. LastClaimDate는 날짜(.Date)만 담는다
    public Attendance(int claimedCount, DateTime? lastClaimDate);

    public bool CanClaim(DateTime today);                   // 이슈 2에서 있음
    public int GetTodayDay(DateTime today);                 // 바뀜: 받은 칸이 7이고 LastClaimDate < today이면 1 (ADR-1)
    public AttendanceSlotState GetSlotState(int day, DateTime today); // 바뀜: 새 바퀴(7칸을 받은 다음 날)에는 1일차 Ready, 나머지 Locked
    public bool TryClaim(DateTime today);                   // 바뀜: 받은 칸이 7이면 1로, 아니면 하나 늘리고 LastClaimDate = today.Date
}
```
- 결석해도 1일차로 돌아가지 않는다(칸 수와 날짜 비교만으로 이미 성립한다).

### `Assets/01_Script/Outgame/Attendance/5.Repository/IAttendanceRepository.cs`
```csharp
// 출석 기록을 저장하고 불러오는 저장소
public interface IAttendanceRepository
{
    void Save(Attendance attendance);
    Attendance Load();
}
```

### `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs`
```csharp
// 출석 기록을 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string DateFormat = "yyyy-MM-dd";
    // 키: Attendance_<이메일>_ClaimedCount (int), Attendance_<이메일>_LastClaimDate (string, 날짜 없음은 "")

    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email);   // 이메일이 null/빈 문자열이면 ArgumentException
    public void Save(Attendance attendance);                // PlayerPrefs.Save는 하지 않는다
    public Attendance Load();                               // 없거나 깨졌으면 처음 상태 new Attendance()
}
```

### `Assets/01_Script/Outgame/Attendance/2.UseCase/LoadAttendanceUseCase.cs`
```csharp
// 로그인한 이메일로 출석 기록을 불러오게 하는 유스케이스 (싱글톤을 바로 불러 Play로 확인한다)
public class LoadAttendanceUseCase
{
    public void Execute();   // AccountManager.Instance.Email 읽기 → 없으면 InvalidOperationException → AttendanceManager.Instance.Load(email)
}
```

### `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (이슈 2 파일에 더한다)
```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private IAttendanceRepository _repository;   // Load 전에는 null

    public void Load(string email);              // PlayerPrefsAttendanceRepository(email)를 만들어 _attendance를 불러온 값으로 바꾼다. 저장은 하지 않는다
    public bool TryClaim();                      // 바뀜: 엔티티 수령 성공 → _repository가 있으면 Save → OnAttendanceChanged → true
}
```

### `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` (이슈 1 파일에 더한다)
- `Start`에서 버튼 연결 전에 `new LoadAttendanceUseCase().Execute()`를 한 번 부른다.

### 실패하는 경우
| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance(int, DateTime?)` | `claimedCount`가 0~7 밖(-1, 8) | `ArgumentOutOfRangeException` (매개변수 `claimedCount`, 값 포함) |
| `Attendance(int, DateTime?)` | `claimedCount > 0`인데 `lastClaimDate`가 null | `ArgumentException` (매개변수 `lastClaimDate`) |
| `Attendance(int, DateTime?)` | `claimedCount == 0`인데 `lastClaimDate`가 있음 | `ArgumentException` (매개변수 `lastClaimDate`) |
| `PlayerPrefsAttendanceRepository(string)` | 이메일이 null 또는 빈 문자열 | `ArgumentException` (매개변수 `email`) |
| `PlayerPrefsAttendanceRepository.Load` | 저장값이 없음 | 처음 상태(0칸, 날짜 없음) |
| `PlayerPrefsAttendanceRepository.Load` | 칸 수가 0~7 밖, 날짜가 `yyyy-MM-dd`로 읽히지 않음, 칸이 있는데 날짜가 없음, 칸이 0인데 날짜가 있음 | 예외 없이 처음 상태 |
| `LoadAttendanceUseCase.Execute` | `AccountManager.Instance.Email`이 null이거나 빈 문자열 | `InvalidOperationException` (Play로 확인) |
| `AttendanceManager.Load` | 이메일이 null/빈 문자열 | 저장소 생성자의 `ArgumentException`이 그대로 난다 (Play로 확인) |

### 이 이슈에서 만들지 않는 것
- `Load` 뒤 변경 이벤트 — 쓰는 화면이 없다(팝업과 칸은 `Load` 뒤에 시작한다, ADR-5). 필요해지면 이슈 4에서
- `RedDot`, 자동 열기 — 이슈 4에서
- 앱 복귀 날짜 변경 알림, 시계 역행 규칙과 경고 로그 — 이슈 5에서
- 재화 저장소의 계정별 키 — 이슈 6에서

## 판단해서 정한 것
- 값 생성자 이름과 순서는 `Attendance(int claimedCount, DateTime? lastClaimDate)`로 했다. ADR-1의 "`Upgrade` 생성자와 같은 방식"에 따라 범위 밖은 `ArgumentOutOfRangeException`, 짝이 안 맞는 값은 `ArgumentException`이다.
- 날짜 없음은 `LastClaimDate` 키에 빈 문자열로 저장한다. 키를 지우는 방식도 가능하지만 `Save`가 항상 같은 두 키를 쓰는 편이 단순하다.
- `LoadAttendanceUseCase`에는 `CanExecute`를 두지 않는다. ADR-5가 `Execute` 하나만 정했다.
- 저장소 생성자의 빈 이메일 예외는 `PlayerPrefsUpgradeRepository`를 따라 `ArgumentException`이다.

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`(이슈 2 파일에 더한다), `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs`

날짜 D는 테스트의 고정 날짜(예: 2026-01-01)다. 저장소 테스트는 테스트용 이메일 키만 쓰고 끝나면 지운다. `[이미 동작]`은 이슈 2에서 만든 규칙 때문에 값 생성자 껍데기만 있으면 지금도 통과하는 시나리오다.

### Attendance (다음 날, 결석, 7일 순환)
- [x] [정상] [이미 동작] `Attendance.GetTodayDay` — D에 1칸째를 받은 상태에서 D+1에 부르면 2다
- [x] [정상] [이미 동작] `Attendance.CanClaim` — D에 1칸째를 받은 상태에서 D+1에 부르면 true다
- [x] [경계] [이미 동작] `Attendance.GetTodayDay` — D에 2칸째를 받은 상태에서 D+3에 부르면 1로 돌아가지 않고 3이다
- [x] [정상] [이미 동작] `Attendance.GetSlotState` — D-1에 2칸째를 받은 상태에서 D에 1·2일차를 부르면 모두 Claimed다
- [x] [정상] [이미 동작] `Attendance.GetSlotState` — D-1에 2칸째를 받은 상태에서 D에 3일차를 부르면 Ready다
- [x] [정상] [이미 동작] `Attendance.GetSlotState` — D-1에 2칸째를 받은 상태에서 D에 4~7일차를 부르면 모두 Locked다
- [x] [경계] [이미 동작] `Attendance.GetSlotState` — D에 2칸째를 받은 상태에서 D에 3일차를 부르면 Locked다
- [x] [경계] [이미 동작] `Attendance.TryClaim` — D-1에 6칸째를 받은 상태에서 D에 부르면 ClaimedCount가 7이다
- [x] [경계] [이미 동작] `Attendance.GetSlotState` — D-1에 6칸째를 받고 D에 7칸째를 받은 상태에서 D에 1~7일차를 부르면 모두 Claimed다
- [x] [경계] [이미 동작] `Attendance.CanClaim` — D에 7칸째를 받은 상태에서 D에 부르면 false다
- [x] [경계] [이미 동작] `Attendance.GetTodayDay` — D에 7칸째를 받은 상태에서 D에 부르면 7이다
- [x] [경계] [이미 동작] `Attendance.CanClaim` — D에 7칸째를 받은 상태에서 D+1에 부르면 true다
- [x] [경계] `Attendance.GetTodayDay` — D에 7칸째를 받은 상태에서 D+1에 부르면 1이다
- [x] [경계] `Attendance.GetSlotState` — D에 7칸째를 받은 상태에서 D+1에 1일차를 부르면 Ready다
- [x] [경계] `Attendance.GetSlotState` — D에 7칸째를 받은 상태에서 D+1에 2~7일차를 부르면 모두 Locked다
- [x] [경계] [이미 동작] `Attendance.TryClaim` — D에 7칸째를 받은 상태에서 D+1에 부르면 true를 돌려준다
- [x] [경계] `Attendance.TryClaim` — D에 7칸째를 받은 상태에서 D+1에 받으면 ClaimedCount가 1이다
- [x] [경계] [이미 동작] `Attendance.TryClaim` — D에 7칸째를 받은 상태에서 D+1에 받으면 LastClaimDate가 D+1이다

### Attendance (저장된 값으로 만들기)
- [x] [정상] `Attendance(int, DateTime?)` — 3칸, 날짜 D로 만들면 ClaimedCount가 3이다
- [x] [정상] `Attendance(int, DateTime?)` — 3칸, 날짜 D로 만들면 LastClaimDate가 D다
- [x] [경계] `Attendance(int, DateTime?)` — 0칸, 날짜 null로 만들면 예외 없이 ClaimedCount가 0이다
- [x] [경계] `Attendance(int, DateTime?)` — 7칸, 날짜 D로 만들면 예외 없이 ClaimedCount가 7이다
- [x] [경계] `Attendance(int, DateTime?)` — 날짜에 시각이 붙어 있으면(D 12:00) LastClaimDate는 날짜만 담은 D다
- [x] [예외] `Attendance(int, DateTime?)` — 받은 칸이 -1이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] `Attendance(int, DateTime?)` — 받은 칸이 8이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] `Attendance(int, DateTime?)` — 받은 칸이 3인데 날짜가 null이면 ArgumentException을 던진다
- [x] [예외] `Attendance(int, DateTime?)` — 받은 칸이 0인데 날짜가 D이면 ArgumentException을 던진다

### PlayerPrefsAttendanceRepository
- [x] [예외] `PlayerPrefsAttendanceRepository(string)` — 이메일이 null이면 ArgumentException을 던진다
- [x] [예외] `PlayerPrefsAttendanceRepository(string)` — 이메일이 빈 문자열이면 ArgumentException을 던진다
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 3칸, 날짜 D인 출석을 이메일 A로 저장하고 이메일 A로 불러오면 ClaimedCount가 3이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 3칸, 날짜 D인 출석을 이메일 A로 저장하고 이메일 A로 불러오면 LastClaimDate가 D다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 처음 상태(0칸, 날짜 없음)를 저장하고 불러오면 처음 상태다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 7칸, 날짜 D인 출석을 저장하고 불러오면 ClaimedCount가 7이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 같은 이메일로 1칸을 저장한 뒤 2칸을 저장하고 불러오면 ClaimedCount가 2다
- [x] [정상] `PlayerPrefsAttendanceRepository.Save` — 이메일 A로 3칸을 저장하면 키 `Attendance_<A>_ClaimedCount`에 3이 들어 있다
- [x] [정상] `PlayerPrefsAttendanceRepository.Save` — 이메일 A로 날짜 D를 저장하면 키 `Attendance_<A>_LastClaimDate`에 `yyyy-MM-dd` 문자열이 들어 있다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 이메일 A로만 저장하고 이메일 B로 불러오면 처음 상태(0칸, 날짜 없음)다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 아무것도 저장하지 않은 이메일로 불러오면 예외 없이 처음 상태다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 저장된 칸 수가 9이면 예외 없이 처음 상태다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 저장된 칸 수가 -1이면 예외 없이 처음 상태다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 저장된 날짜 문자열이 읽을 수 없는 글자("abc")이면 예외 없이 처음 상태다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 저장된 날짜가 `yyyy-MM-dd` 꼴이 아니면("2026/01/01") 예외 없이 처음 상태다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수가 3인데 날짜가 비어 있으면 예외 없이 처음 상태다
- [x] [예외] `PlayerPrefsAttendanceRepository.Load` — 칸 수가 0인데 날짜가 저장돼 있으면 예외 없이 처음 상태다

## 완료 조건 대조

| 완료 조건(EditMode) | 시나리오 |
| --- | --- |
| Given D에 1칸째를 받은 출석, When D+1에 `GetTodayDay`, Then 2이고 `CanClaim`은 true | `Attendance.GetTodayDay` D+1 → 2 / `Attendance.CanClaim` D+1 → true |
| Given D에 2칸째를 받은 출석, When D+3에 `GetTodayDay`, Then 3 | `Attendance.GetTodayDay` D+3 → 3 |
| Given D-1에 2칸째를 받은 출석, When D에 1~7일차 `GetSlotState`, Then 1·2 Claimed, 3 Ready, 4~7 Locked | `GetSlotState` 1·2일차 Claimed / 3일차 Ready / 4~7일차 Locked |
| Given D에 2칸째를 받은 출석, When D에 3일차 `GetSlotState`, Then Locked | `GetSlotState` D에 2칸째, 3일차 Locked |
| Given D-1에 6칸째를 받은 출석, When D에 `TryClaim`, Then 7칸이고 모두 Claimed, `CanClaim` false | `TryClaim` ClaimedCount 7 / `GetSlotState` 1~7일차 Claimed / `CanClaim` D에 false |
| Given D에 7칸째, When D+1에 `GetTodayDay`와 `GetSlotState`, Then 1이고 1일차 Ready, 2~7 Locked | `GetTodayDay` D+1 → 1 / `GetSlotState` 1일차 Ready / 2~7일차 Locked |
| Given D에 7칸째, When D+1에 `TryClaim`, Then 1칸, 날짜 D+1 | `TryClaim` ClaimedCount 1 / LastClaimDate D+1 |
| Given 받은 칸 -1, 8, 칸 있는데 날짜 없음, 칸 0인데 날짜 있음, When `Attendance`를 만들면, Then 예외 | 값 생성자 [예외] -1 / 8 / 3칸 날짜 null / 0칸 날짜 D |
| Given 3칸, 날짜 D를 이메일 A로 저장, When A로 불러오면, Then 3칸, 날짜 D | `Load` 3칸 / 날짜 D |
| Given A로만 저장, When B로 불러오면, Then 처음 상태 | `Load` 이메일 B 처음 상태 |
| Given 칸 9, 읽을 수 없는 날짜, 맞지 않는 칸·날짜가 저장됨, When 불러오면, Then 예외 없이 처음 상태 | `Load` [예외] 9 / "abc" / 3칸 날짜 없음 / 0칸 날짜 있음 |

완료 조건 없음(시그니처에서 나옴): 값 생성자의 정상·경계 5개(3칸 D 두 개, 0칸, 7칸, 시각 제거)와 칸 수 -1(완료 조건의 "-1이나 8"에 포함되지만 별도 시나리오), `GetTodayDay`·`CanClaim` D 7칸째 당일 3개, `CanClaim` D+1 7칸째, `TryClaim` D+1 7칸째 true, 저장소 생성자 null·빈 이메일(ADR-5), 저장소 왕복의 처음 상태·7칸·덮어쓰기, 키 형식 2개(ADR-5), 아무것도 저장하지 않음, 칸 수 -1, 날짜 형식 불일치. `LoadAttendanceUseCase`, `AttendanceManager`, `UI_AttendanceButton`은 싱글톤·MonoBehaviour에 기대므로 시나리오로 만들지 않고 Play로 확인한다(ADR-4, ADR-5).

## Play로 확인

issues.md 이슈 3에서 옮겨 온 것이다. 구현 뒤 Play 모드에서 확인한다. LoginScene에서 시작해 로그인한 뒤 확인한다.

- [x] Given 계정 A로 오늘 1일차를 받은 상태에서, When 재생을 멈췄다가 다시 로그인해 출석 창을 열면, Then 1일차는 `Check`, `ClaimButton`은 비활성이다.
- [x] Given 계정 A로 오늘 1일차를 받은 상태에서, When 기기 날짜를 다음 날로 바꾸고 다시 재생하면, Then 2일차가 `Ready`이고, 받으면 젬이 20 는다.
- [x] Given 계정 A로 2일차까지 받은 상태에서, When 기기 날짜를 사흘 뒤로 바꾸고 다시 재생하면, Then 1일차로 돌아가지 않고 3일차가 `Ready`다.
- [x] Given 계정 A로 7일차까지 받은 날에, When 출석 창을 열면, Then 일곱 칸이 모두 `Check`이다. 기기 날짜를 다음 날로 바꾸고 다시 재생하면, Then 1일차만 `Ready`이고 나머지 체크는 사라진다.
- [x] Given 계정 A로 1일차를 받은 상태에서, When 같은 기기에서 계정 B로 로그인하면, Then B의 출석 창은 1일차가 `Ready`다.

## 자율 루프 STOP

- 2026-12-08 [Red] 「이미 동작」 표시 없이 처음부터 통과한 테스트 2개:
  - `TryClaim_D에_7칸째를_받은_상태에서_D_더하기_1에_부르면_true를_돌려준다`
  - `TryClaim_D에_7칸째를_받은_상태에서_D_더하기_1에_받으면_LastClaimDate가_D_더하기_1이다`
  - 이유: 지금 `TryClaim`이 7칸째 다음 날에도 true를 돌려주고 날짜를 적는다. 받은 칸이 1로 돌아가는지는 아직 구현 전이라 그 테스트만 실패한다. 시나리오 쪽에 `[이미 동작]`을 붙이거나, 이 둘을 7일 순환 시나리오에 합칠지 사람이 정해야 한다.
- 새 테스트 44개: 구현 없음 26, 아직 안 함 4, 이미 동작 통과 12(표시됨) + 2(표시 안 됨). 기존 테스트 67개 통과.
- 2026-12-08 해결: 사람이 위 두 시나리오를 `[이미 동작]`으로 표시하기로 정했다. 표시를 고친 뒤 Red는 통과(새 테스트 44개: 구현 없음 26, 아직 안 함 4, 이미 동작 통과 14)로 보고 Green부터 이어서 한다.
- 변경은 되돌리지 않고 커밋하지 않은 채로 둔다.
- 2026-12-08 [Green] OK (1번째 시도, 실패 30개 → 0개, 전체 111/111). 엔티티 값 생성자·7일 순환과 `PlayerPrefsAttendanceRepository`만 구현했다. 매니저·유스케이스·UI는 EditMode 테스트 대상이 아니라 Green 범위에서 뺐다.
- 2026-12-08 [검증] EditMode 11/11 충족. Play 5개 모두 `codeReady: false`: `LoadAttendanceUseCase`가 없고, `AttendanceManager`에 `Load(string email)`과 저장소 저장이 없고(`TryClaim`이 저장하지 않음), `UI_AttendanceButton.Start`가 유스케이스를 부르지 않는다. 이 코드를 쓸 단계가 자율 루프에 없어 STOP한다.
- 검증이 제안한 시나리오(추가 여부는 사람이 정한다):
  - D-1에 7칸째를 받고 D에 1일차를 부르면 Ready다(결석 없이 이어지는 새 바퀴)
  - D에 7칸째를 받고 D+5에 `GetTodayDay`를 부르면 1이다(오래 쉰 뒤 새 바퀴)
  - D에 7칸째, D+1에 받은 뒤 D+1에 다시 `TryClaim`하면 false이고 ClaimedCount는 1이다
  - 날짜 없는 처음 상태를 저장하면 `LastClaimDate` 키에 빈 문자열이 들어 있다
  - 날짜가 시각이 붙은 값("2026-01-01 12:00")으로 저장돼 있어도 예외 없이 처음 상태다
- 변경은 되돌리지 않고 커밋하지 않은 채로 둔다.
- 2026-12-08 해결: 사람이 매니저·유스케이스·UI를 루프 밖에서 직접 쓰기로 했다. `LoadAttendanceUseCase`, `AttendanceManager.Load`와 `TryClaim` 저장, `UI_AttendanceButton.Start` 호출을 추가했고 EditMode 111/111 통과. Play 5개를 확인했다(저장 뒤 다시 재생해도 1일차 Check, 계정 B는 1일차 Ready, 어제 1칸 → 2일차 Ready 후 젬 +20, 사흘 전 2칸 → 3일차 Ready, 7칸 오늘은 전부 Check, 7칸 어제는 1일차만 Ready). 기기 날짜 대신 저장된 마지막 수령 날짜를 바꿔 확인했다. 검증 이후 Refactor부터 이어서 한다.
