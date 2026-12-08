# 출석체크 이슈

- 기준 문서: [prd.md](prd.md)
- 이슈 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 있도록 나눴다. 위 이슈의 결과를 아래 이슈가 쓴다.
- 완료 조건은 Given-When-Then으로 적는다. EditMode 테스트로 확인할 수 없는 것은 「Play로 확인」에 따로 적는다.

| 순서 | 이슈 | 화면에서 보이는 동작 | 먼저 정할 것 |
| --- | --- | --- | --- |
| 1 | 출석 창을 열어 7일 보상 보기 | 버튼으로 창을 열고 닫으며 일곱 칸의 보상을 본다 | 없음 |
| 2 | 오늘 보상 받기 | 오늘 칸에서 보상을 받으면 재화가 늘고 칸이 체크된다 | 변경 이벤트 시그니처(ADR-4 TODO) |
| 3 | 출석 기록을 계정별로 저장하고 다음 날 이어 받기 | 다시 켜도 기록이 남고, 다음 날 다음 칸을 받는다 | 없음(ADR-5에서 정함) |
| 4 | 받을 보상이 있으면 창 자동 열기와 `RedDot` | 들어오자마자 창이 열리고 버튼에 알림 점이 보인다 | 없음 |
| 5 | 앱 복귀 때 날짜 변경 반영과 시계 역행 경고 | 날짜가 바뀐 뒤 돌아오면 알림 점과 버튼이 바뀐다 | 없음 |
| 6 | 골드·젬을 계정별로 저장 | 다른 계정으로 로그인하면 재화가 따로 보인다 | 재화 저장소가 이메일을 받는 방식 |

---

## 이슈 1. 출석 창을 열어 7일 보상 보기

### 설명

HUD의 출석 버튼으로 출석 창을 열고 닫으며, 일곱 칸에 데이터 에셋의 보상을 그린다. 아직 받기는 되지 않는다.

작업 범위

- `4.Domain`: `AttendanceReward`, `AttendanceRewardTableSO`(`Validate()` 포함)
- `Assets/07_Data/AttendanceRewardTable.asset`: 젬 10, 젬 20, 골드 1,000,000, 젬 50, 젬 100, 젬 500, 젬 1000
- `3.Manager`: `AttendanceManager`(테이블을 받고 `Awake`에서 검사, `GetReward(day)`)를 GameScene의 `--- Manager ---` 아래에 둔다.
- `UI/Attendance`
  - `UI_AttendanceButton`: 누르면 창을 연다.
  - `UI_AttendancePopup`: `CloseButton`으로 닫고, `Start`에서 `Confetti`를 끈다. 이 이슈에서는 `ClaimButton`을 비활성으로 둔다.
  - `UI_AttendanceSlot`: `Day`("N일차"), `Amount`, `Coin` 아이콘(골드·젬)을 그리고, `Highlight`와 `Check`를 끈다. 연결한 연출(`Slot7`의 `FxRays`, `FxGlow`, `FxSparkle`)도 끈다.
- 프리팹과 씬: `UI_AttendancePopup`을 `--- UI ---` 아래에 꺼진 채로 두고, `Slot1`의 `Coin` 투명도를 1로 맞춘다(Unity Editor에서).
- 테스트: `Tests/Editor/Attendance/AttendanceRewardTableTests.cs`

관련 결정: ADR-3, ADR-6, ADR-7

### 완료 조건

EditMode 테스트

- Given 골드·젬 수량이 모두 0보다 큰 7줄 표가 있을 때, When `Validate()`를 부르면, Then 예외가 나지 않는다.
- Given 6줄이나 8줄인 표가 있을 때, When `Validate()`를 부르면, Then 줄 수가 틀렸다는 `InvalidOperationException`이 난다.
- Given 수량이 0, 음수, 무한대인 줄이 있는 표가 있을 때, When `Validate()`를 부르면, Then 몇 번째 줄이 틀렸는지 적은 `InvalidOperationException`이 난다.
- Given 재화 종류가 골드·젬이 아닌(`CurrencyType.Count`) 줄이 있는 표가 있을 때, When `Validate()`를 부르면, Then `InvalidOperationException`이 난다.

Play로 확인

- Given GameScene을 재생한 상태에서, When HUD의 `AttendanceButton`을 누르면, Then 출석 창이 열리고 일곱 칸에 "1일차"~"7일차"와 표의 수량이 보인다.
- Given 열린 출석 창에서, When 칸의 아이콘을 보면, Then 3일차만 골드 아이콘이고 나머지는 젬 아이콘이다.
- Given 열린 출석 창에서, When 화면을 보면, Then `Confetti`, `FxRays`, `FxGlow`, `FxSparkle`이 보이지 않는다. 어느 칸에도 `Highlight`와 `Check`가 켜져 있지 않고, `ClaimButton`은 비활성이다.
- Given 열린 출석 창에서, When `CloseButton`을 누르면, Then 창이 닫힌다.
- Given `AttendanceManager`에 테이블이 연결되지 않았거나 7줄이 아닐 때, When GameScene을 재생하면, Then Console에 무엇이 틀렸는지 적은 예외가 난다.
- Given 1080×2400 세로 화면에서, When 출석 창을 열면, Then 글자가 `LilitaOne SDF` 또는 `ONE-Mobile-POP SDF`로 칸 안에 들어간다.

---

## 이슈 2. 오늘 보상 받기

### 설명

오늘 받을 칸을 강조하고, 「보상 수령」을 누르면 보상만큼 재화를 늘린 뒤 그 칸을 체크한다. 이 이슈의 규칙은 화면에서 보이는 첫 수령과 같은 날 두 번 받기까지다. 다음 날, 결석, 7일 순환은 날짜가 바뀌어야 보이므로 기록을 저장하는 이슈 3에서, 시계 역행은 이슈 5에서 더한다. 이 이슈에서는 출석 기록을 저장하지 않으므로, 다시 재생하면 다시 받을 수 있다(이슈 3에서 해결).

수령 순서(출석 기록을 먼저 바꾸고, 성공했을 때만 재화 지급)는 유스케이스가 싱글톤을 바로 불러 EditMode로 테스트하지 않고 Play로 확인한다(ADR-4).

작업 범위

- `4.Domain`: `Attendance`(처음 상태에서 받기, 같은 날 두 번 막기), `IReadOnlyAttendance`, `AttendanceSlotState`, `IDateProvider`, `DeviceDateProvider`
- `3.Manager`: `AttendanceManager`가 `Awake`에서 `DeviceDateProvider`를 만들고 `Attendance`를 든다. `CanClaimToday`, `TodayDay`, `GetSlotState(day)`, `TryClaim()`과 변경 이벤트를 더한다.
- `2.UseCase`: `ClaimAttendanceRewardUseCase`
- `UI/Attendance`: 팝업이 `ClaimButton`을 유스케이스에 연결하고, 칸이 `GetSlotState`대로 `Highlight`와 `Check`를 켜고 끈다. 둘 다 변경 이벤트를 구독해 다시 그린다.
- 테스트: `Tests/Editor/Attendance/AttendanceTests.cs`

먼저 정할 것: 변경 이벤트 시그니처(ADR-4 TODO)

관련 결정: ADR-1, ADR-2, ADR-4, ADR-7

### 완료 조건

EditMode 테스트 (날짜 D를 기준으로 한다)

- Given 받은 적이 없는 출석이 있을 때, When D에 `CanClaim`과 `GetTodayDay`를 부르면, Then true와 1이다.
- Given 받은 적이 없는 출석이 있을 때, When D에 `TryClaim`을 부르면, Then true를 돌려주고 받은 칸은 1, 마지막 수령 날짜는 D다.
- Given D에 이미 받은 출석이 있을 때, When D에 다시 `TryClaim`을 부르면, Then false를 돌려주고 상태가 바뀌지 않는다.
- Given 받은 적이 없는 출석이 있을 때, When D에 1~7일차의 `GetSlotState`를 부르면, Then 1일차는 `Ready`, 2~7일차는 `Locked`다.
- Given D에 1칸째를 받은 출석이 있을 때, When D에 1~7일차의 `GetSlotState`를 부르면, Then 1일차는 `Claimed`, 2~7일차는 `Locked`다.

Play로 확인

- Given 처음 재생한 상태에서, When 출석 창을 열면, Then 1일차 칸에 `Highlight`가 켜지고 `ClaimButton`이 활성이다.
- Given 1일차가 강조된 창에서, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고 1일차 칸이 `Check`로 바뀐다. `Highlight`는 꺼지고 `ClaimButton`은 비활성이 되며, 창은 열린 채로 남는다.
- Given 1일차가 강조된 창에서, When `ClaimButton`을 빠르게 여러 번 누르면, Then 젬은 10만 는다(수령 순서 확인: 출석 기록을 바꾸지 못한 수령은 재화를 늘리지 않는다).
- Given 오늘 받은 상태에서, When 창을 닫았다가 다시 열면, Then 1일차는 `Check`, `ClaimButton`은 비활성 그대로다.

---

## 이슈 3. 출석 기록을 계정별로 저장하고 다음 날 이어 받기

### 설명

출석 기록(받은 칸 수, 마지막 수령 날짜)을 로그인한 이메일별로 PlayerPrefs에 저장하고 불러온다. 다시 켜도 같은 날 두 번 받지 못하고, 다음 날에는 다음 칸을 받는다. 날짜가 바뀌는 것을 화면에서 볼 수 있게 되는 이슈라, 다음 날, 결석, 7일 순환 규칙을 여기서 엔티티에 더한다.

작업 범위

- `4.Domain`: `Attendance`에 다음 날·결석·7일 순환 규칙과, 저장값으로 만들 때의 생성자 검사를 더한다.
- `5.Repository`: `IAttendanceRepository`, `PlayerPrefsAttendanceRepository`(키 `Attendance_<이메일>_ClaimedCount`, `Attendance_<이메일>_LastClaimDate`, 날짜는 `yyyy-MM-dd`, 깨진 값은 처음 상태로)
- `2.UseCase`: `LoadAttendanceUseCase`가 `AccountManager.Instance.Email`을 읽어 `AttendanceManager.Load(string email)`에 넘긴다. 이메일이 없으면 `InvalidOperationException`을 던진다(ADR-5).
- `3.Manager`: `AttendanceManager`가 `Load(string email)`에서 저장소를 만들어 기록을 불러오고, `TryClaim()`에서 저장한 뒤 이벤트를 낸다. `Load` 전에는 처음 상태를 들고 저장하지 않는다.
- `UI`: `UI_AttendanceButton`이 `Start`에서 `LoadAttendanceUseCase`를 실행한다.
- 테스트: `Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs`. 테스트용 이메일 키만 쓰고, 끝나면 지운다.

먼저 정할 것: 없음(ADR-5에서 정함)

관련 결정: ADR-1, ADR-5

### 완료 조건

EditMode 테스트 (엔티티, 날짜 D를 기준으로 한다)

- Given D에 1칸째를 받은 출석이 있을 때, When D+1에 `GetTodayDay`를 부르면, Then 2이고 `CanClaim`은 true다.
- Given D에 2칸째를 받은 출석이 있을 때, When D+3에 `GetTodayDay`를 부르면, Then 1로 돌아가지 않고 3이다.
- Given D-1에 2칸째를 받은 출석이 있을 때, When D에 1~7일차의 `GetSlotState`를 부르면, Then 1·2일차는 `Claimed`, 3일차는 `Ready`, 4~7일차는 `Locked`다.
- Given D에 2칸째를 받은 출석이 있을 때, When D에 3일차의 `GetSlotState`를 부르면, Then `Locked`다.
- Given D-1에 6칸째를 받은 출석이 있을 때, When D에 `TryClaim`을 부르면, Then 받은 칸이 7이고, D의 1~7일차 `GetSlotState`는 모두 `Claimed`, `CanClaim`은 false다.
- Given D에 7칸째를 받은 출석이 있을 때, When D+1에 `GetTodayDay`와 `GetSlotState`를 부르면, Then 1이고 1일차는 `Ready`, 2~7일차는 `Locked`다.
- Given D에 7칸째를 받은 출석이 있을 때, When D+1에 `TryClaim`을 부르면, Then 받은 칸이 1, 마지막 수령 날짜가 D+1이 된다.
- Given 받은 칸이 -1이나 8, 또는 받은 칸이 있는데 날짜가 없거나 받은 칸이 0인데 날짜가 있는 값이 있을 때, When `Attendance`를 만들면, Then 예외가 난다.

EditMode 테스트 (저장소)

- Given 받은 칸 3, 마지막 수령 날짜 D인 출석을 이메일 A로 저장했을 때, When 이메일 A로 불러오면, Then 받은 칸 3, 마지막 수령 날짜 D다.
- Given 이메일 A로만 저장했을 때, When 이메일 B로 불러오면, Then 처음 상태(0칸, 날짜 없음)다.
- Given 받은 칸이 9이거나 날짜 문자열을 읽을 수 없거나 받은 칸과 날짜가 서로 맞지 않는 값이 저장돼 있을 때, When 불러오면, Then 예외 없이 처음 상태다.

Play로 확인

- Given 계정 A로 오늘 1일차를 받은 상태에서, When 재생을 멈췄다가 다시 로그인해 출석 창을 열면, Then 1일차는 `Check`, `ClaimButton`은 비활성이다.
- Given 계정 A로 오늘 1일차를 받은 상태에서, When 기기 날짜를 다음 날로 바꾸고 다시 재생하면, Then 2일차가 `Ready`이고, 받으면 젬이 20 는다.
- Given 계정 A로 2일차까지 받은 상태에서, When 기기 날짜를 사흘 뒤로 바꾸고 다시 재생하면, Then 1일차로 돌아가지 않고 3일차가 `Ready`다.
- Given 계정 A로 7일차까지 받은 날에, When 출석 창을 열면, Then 일곱 칸이 모두 `Check`이다. 기기 날짜를 다음 날로 바꾸고 다시 재생하면, Then 1일차만 `Ready`이고 나머지 체크는 사라진다.
- Given 계정 A로 1일차를 받은 상태에서, When 같은 기기에서 계정 B로 로그인하면, Then B의 출석 창은 1일차가 `Ready`다.

---

## 이슈 4. 받을 보상이 있으면 창 자동 열기와 `RedDot`

### 설명

GameScene에 들어왔을 때 오늘 받을 보상이 있으면 출석 창을 자동으로 열고, HUD 출석 버튼의 `RedDot`을 받을 보상이 있을 때만 켠다.

작업 범위

- `UI_AttendanceButton`: `Start`에서 처음 상태를 그리고, 받을 보상이 있으면 팝업을 연다. 변경 이벤트를 구독해 `RedDot`을 켜고 끄며, `OnDestroy`에서 구독을 해제한다.

관련 결정: ADR-7

### 완료 조건

EditMode 테스트

- 없음. 판정은 이슈 2의 `CanClaim` 테스트가 맡는다.

Play로 확인

- Given 오늘 아직 받지 않은 계정으로, When 로그인해 GameScene에 들어가면, Then 출석 창이 자동으로 열리고 `RedDot`이 켜져 있다.
- Given 오늘 이미 받은 계정으로, When 로그인해 GameScene에 들어가면, Then 출석 창이 열리지 않고 `RedDot`이 꺼져 있다.
- Given 자동으로 열린 창에서, When `ClaimButton`을 누르면, Then `RedDot`이 바로 꺼진다.
- Given 자동으로 열린 창에서, When `CloseButton`을 누르면, Then 창이 닫히고 다시 들어오기 전까지 저절로 열리지 않는다.

---

## 이슈 5. 앱 복귀 때 날짜 변경 반영과 시계 역행 경고

### 설명

게임을 켠 채로 다른 앱에 갔다가 돌아왔을 때 날짜가 바뀌었으면, 매니저가 변경 이벤트를 한 번 내서 `RedDot`과 출석 창을 함께 갱신한다. 기기 시계가 마지막 수령 날짜보다 이전이면 경고 로그 한 줄을 남긴다.

작업 범위

- `Attendance`: 오늘이 마지막 수령 날짜보다 이전이면 받을 수 없다는 규칙을 더한다.
- `AttendanceManager`: `OnApplicationFocus(true)`에서 오늘 날짜를 마지막으로 확인한 날짜와 비교해, 다르면 변경 이벤트를 한 번 낸다.
- `AttendanceManager`: 오늘이 마지막 수령 날짜보다 이전이면 `Debug.LogWarning` 한 줄을 남긴다. 안내 화면은 넣지 않는다.

관련 결정: ADR-1, ADR-7

### 완료 조건

EditMode 테스트

- Given D에 받은 출석이 있을 때, When D-1에 `CanClaim`을 부르면, Then false다.
- Given D에 받은 출석이 있을 때, When D-1에 `TryClaim`을 부르면, Then false를 돌려주고 상태가 바뀌지 않는다.

Play로 확인 (기기에서 날짜를 바꿔 확인한다. 날짜 변경 도구는 넣지 않는다)

- Given 오늘 받은 상태로 게임을 켜 둔 채, When 다른 앱으로 가서 기기 날짜를 다음 날로 바꾸고 돌아오면, Then `RedDot`이 켜진다. 창이 열려 있었다면 다음 칸이 `Ready`, `ClaimButton`이 활성으로 바뀐다.
- Given 게임을 켜 둔 채, When 날짜를 바꾸지 않고 다른 앱에 갔다 돌아오면, Then `RedDot`과 출석 창이 그대로다.
- Given 앱 복귀로 날짜가 바뀌었을 때, When 화면을 보면, Then 출석 창이 저절로 열리지는 않는다(자동 열기는 GameScene 진입 때만).
- Given 오늘 받은 상태에서, When 기기 날짜를 하루 전으로 바꾸고 돌아오거나 다시 재생하면, Then `ClaimButton`은 비활성이고 Console에 경고 로그가 한 줄 남는다.

---

## 이슈 6. 골드·젬을 계정별로 저장

### 설명

재화 저장소의 키에 이메일을 넣어, 같은 기기에서도 계정마다 골드·젬을 따로 저장한다. 기존 `Currency_<종류>` 값은 옮기지 않는다.

작업 범위

- `Outgame/Currency/5.Repository/PlayerPrefsCurrencyRepository.cs`: 키가 `<이메일>_Currency_<종류>`로 이미 구현되어 있다(`CurrencyManager.Awake`가 `AccountManager.Instance.Email`을 읽어 저장소 생성자에 넘긴다). 이 이슈에서는 코드를 바꾸지 않고 테스트와 Play 확인으로 계정별 저장을 확인한다.
- 테스트: `Tests/Editor/Currency/PlayerPrefsCurrencyRepositoryTests.cs`. 테스트용 이메일 키만 쓰고, 끝나면 지운다.

관련 결정: ADR-5

### 완료 조건

EditMode 테스트

- Given 이메일 A로 골드 100을 저장했을 때, When 이메일 A로 골드를 불러오면, Then 100이다.
- Given 이메일 A로만 골드 100을 저장했을 때, When 이메일 B로 골드를 불러오면, Then 0이다.
- Given 예전 키 `Currency_Gold`에 값이 있을 때, When 이메일 A로 골드를 불러오면, Then 0이다(옮기지 않는다).

Play로 확인

- Given 계정 A로 카피바라를 눌러 골드를 모으고 출석 보상으로 젬을 받은 뒤, When 계정 B로 로그인하면, Then B의 HUD 젬은 0이고 골드는 A의 값과 다르다(오리 자동 공격으로 쌓인 값만 보인다).
- Given 계정 B로 재화를 모은 뒤, When 다시 계정 A로 로그인하면, Then A의 골드와 젬이 그대로 보인다.
