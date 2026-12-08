# 출석체크 PRD

> 정의서(spec-fixed.md)와 다르면 이 문서를 따른다.

| 항목 | 정의서 | 이 문서 |
| --- | --- | --- |
| 날짜 인터페이스 자리 | 5.Repository에 둔다 | `IDateProvider`와 `DeviceDateProvider` 모두 4.Domain에 둔다(ADR-2) |
| 날짜가 바뀐 뒤 갱신 | 날짜가 바뀐 뒤에도 갱신한다 | 앱으로 돌아올 때 매니저가 한 번 알린다. 켠 채로 자정을 넘길 때는 갱신하지 않는다(ADR-7, 4장) |
| 오늘 칸 표시 | `Highlight`와 `ReadyBg`를 켠다 | `ReadyBg`는 `Highlight`의 자식이라 `Highlight`만 켜고 끈다. 7일차는 `ReadyBg` 대신 `ReadyGlow`다(ADR-7) |
| 수령 연출 | `Sparkle`을 재생한 뒤 `Check`로 바뀐다 | `Sparkle`은 애니메이션이 없는 그림이라 재생하지 않는다. 오늘 칸에서 `Highlight`와 함께 보이고, 수령하면 `Check`로 바로 바뀐다(ADR-7) |
| 다른 연출 | 쓰지 않는다 | 프리팹에서 켜져 있는 `Confetti`, `FxRays`, `FxGlow`, `FxSparkle`을 출석 화면 코드가 시작할 때 끈다(ADR-7) |
| 보상 아이콘 | 정하지 않음 | 칸의 `Coin` 아이콘을 보상 종류에 따라 골드나 젬 그림으로 바꾼다(ADR-7) |
| 시계를 뒤로 돌린 경우 | 정하지 않음 | 오늘이 마지막 수령 날짜보다 이전이면 받을 수 없고, 경고 로그 한 줄만 남긴다(ADR-1) |
| 수령 순서 확인 | 유스케이스가 출석 기록 갱신과 재화 지급을 함께 처리한다고만 적음 | 출석 기록을 먼저 바꾸고 성공했을 때만 재화를 준다. 유스케이스는 싱글톤을 바로 불러 EditMode로 테스트하지 않고 Play로 확인한다(ADR-4, issues.md 이슈 2) |
| 범위 밖 | 3개 항목 | 4장에 모은다 |

- 기준 문서: [spec-fixed.md](spec-fixed.md)
- 원문: [spec-original.md](spec-original.md)

## 1. 개요

### 목적

하루에 한 번 게임에 들어올 이유를 만든다. 매일 출석하면 골드나 젬을 받고, 7일을 채우면 큰 젬 보상을 받는다.

### 범위

포함하는 것은 아래와 같고, 넣지 않는 것은 4장에 모은다.

- 7칸 출석 창(`UI_AttendancePopup`)과 HUD 출석 버튼(`AttendanceButton`)
- 하루 한 번 보상 수령
- 오늘 칸 강조(`Highlight`)와 받은 칸 `Check` 표시
- 받을 보상이 있을 때 팝업 자동 열림, `RedDot` 알림
- 프리팹에 켜져 있는 연출(`Confetti`, `FxRays`, `FxGlow`, `FxSparkle`)을 시작할 때 끄기
- 시계를 뒤로 돌려 받는 것 막기
- 계정(이메일)별 출석 기록 저장, 재화 저장소의 계정별 전환

### 보상

| 일차 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 젬 10 | 젬 20 | 골드 1,000,000 | 젬 50 | 젬 100 | 젬 500 | 젬 1000 |

값은 `Assets/07_Data`의 데이터 에셋에서 읽는다.

### 핵심 규칙

- 하루의 기준은 기기 시계의 날짜이고, 자정에 바뀐다.
- 하루에 한 번만 받는다. 빠진 날이 있어도 1일차로 돌아가지 않고 다음 칸을 받는다.
- 7일차를 받은 날에는 일곱 칸이 모두 체크로 보이고, 다음 출석부터 1일차에서 새 바퀴가 시작된다.

## 2. 사용자 스토리

| ID | 스토리 | 수용 기준 |
| --- | --- | --- |
| US-1 | 플레이어로서, 게임에 들어왔을 때 오늘 받을 보상이 있으면 바로 알고 싶다. | GameScene 진입 시 받을 보상이 있으면 출석 창이 자동으로 열린다. 없으면 열리지 않는다. |
| US-2 | 플레이어로서, 출석 창을 언제든 직접 열어 보고 싶다. | HUD의 `AttendanceButton`을 누르면 출석 창이 열리고, `CloseButton`을 눌러야 닫힌다. |
| US-3 | 플레이어로서, 7일 동안 무엇을 받는지 미리 보고 싶다. | 1~7일차 칸에 데이터 에셋의 보상 종류와 수량이 표시된다. |
| US-4 | 플레이어로서, 오늘 보상을 한 번 눌러 받고 싶다. | 오늘 칸에서 `ClaimButton`을 누르면 보상만큼 골드나 젬이 늘고, HUD의 재화 표시가 갱신된다. 수령 뒤에도 창은 열려 있다. |
| US-5 | 플레이어로서, 이미 받은 날과 오늘 받을 날을 구분해 보고 싶다. | 받은 칸은 `Check`, 오늘 칸은 `Highlight`가 켜진다. 수령하면 그 칸이 바로 `Check`로 바뀐다. |
| US-6 | 플레이어로서, 같은 날 보상을 두 번 받지 못한다는 것을 알 수 있어야 한다. | 오늘 이미 받았으면 `ClaimButton`이 비활성이고 `RedDot`이 꺼진다. |
| US-7 | 플레이어로서, 며칠 빠져도 진행이 초기화되지 않기를 원한다. | 마지막 수령 뒤 며칠이 지나도 다음 칸을 받을 수 있다. |
| US-8 | 플레이어로서, 7일을 채우면 큰 보상을 받고 다시 새 바퀴를 돌고 싶다. | 7일차 수령 날에는 7칸 모두 체크이고, 다음 출석은 1일차로 시작하며 체크가 초기화된다. |
| US-9 | 플레이어로서, 내 계정의 출석과 재화가 다른 계정과 섞이지 않기를 원한다. | 같은 기기에서 다른 이메일로 로그인하면 출석 기록과 골드·젬이 따로 저장되고 불러와진다. |

## 3. 기술 결정

각 결정은 Context / Decision / Alternatives / Consequences로 적는다. 아직 정할 수 없는 부분은 TODO로 두고 이유를 적는다.

전체 구조는 업그레이드와 같은 모양(엔티티, 읽기 전용 인터페이스, 매니저, 유스케이스, 저장소)으로 정했고, 그 결정은 ADR-6에 적는다. ADR-1~5와 ADR-7은 이 선택에 따라 정해지는 세부 결정이다.

### ADR-1. 출석 엔티티와 규칙 메서드

**Context**

- 출석 상태는 "이번 바퀴에서 받은 칸 수"와 "마지막으로 받은 날짜"만 있으면 모든 칸의 표시와 수령 가능 여부를 계산할 수 있다.
- 결석해도 처음으로 돌아가지 않고, 7일차를 받은 날에는 7칸이 모두 체크로 보이며, 다음 출석부터 새 바퀴가 시작된다(spec-fixed.md).
- 날짜 규칙은 경계가 많아(같은 날, 다음 날, 며칠 뒤, 7일차 다음 날) EditMode 테스트로 확인해야 한다.

**Decision**

- `4.Domain`에 엔티티 `Attendance`를 둔다. 상태는 `ClaimedCount`(0~7)와 `LastClaimDate`(`DateTime?`, 날짜만 씀) 두 개다.
- 바깥에는 `IReadOnlyAttendance`로만 내보낸다. 상태는 `TryClaim(today)`로만 바뀐다.
- 규칙 메서드는 모두 오늘 날짜를 인자로 받는다. 엔티티는 시계를 직접 읽지 않는다.

| 메서드 | 규칙 |
| --- | --- |
| `CanClaim(today)` | 받은 적이 없거나 `LastClaimDate < today`이면 true |
| `GetTodayDay(today)` | 오늘 받을(또는 오늘 받은) 일차. 받은 칸이 7이고 `LastClaimDate < today`이면 1 |
| `GetSlotState(day, today)` | `Claimed`, `Ready`, `Locked` 중 하나(`AttendanceSlotState` enum) |
| `TryClaim(today)` | 받을 수 없으면 false. 받은 칸이 7이면 1로, 아니면 하나 늘리고 `LastClaimDate = today` |

- 생성자는 `ClaimedCount`가 0~7 밖이거나, 받은 칸이 있는데 날짜가 없는(또는 그 반대) 값을 예외로 막는다. `Upgrade` 생성자와 같은 방식이다.
- `today`가 `LastClaimDate`보다 이전이면(시계를 뒤로 돌린 경우) 받을 수 없다. 앞으로 돌려서 받는 것은 spec대로 막지 않는다.
- 시계를 뒤로 돌린 것이 보이면 매니저가 `Debug.LogWarning`으로 경고 로그 한 줄만 남긴다. 엔티티는 Unity를 모르므로 로그를 남기지 않는다. 플레이어에게 보이는 안내 화면은 넣지 않는다(4장).

**Alternatives**

- 매니저 필드 두 개로 들고 매니저가 판정(A안): 규칙이 `MonoBehaviour` 안에 들어가 EditMode로 테스트하기 어렵고, 규칙은 4.Domain에 둔다는 `outgame.md`와 어긋나서 고르지 않았다.
- 출석 서비스가 상태와 판정을 숨김(C안): 규칙이 5.Repository 계층에 들어가 업그레이드와 모양이 달라지고 검수하기 어려워서 고르지 않았다.
- 불변 값 객체로 두고 수령 때마다 새 객체를 반환: 테스트는 쉽지만 업그레이드(바뀌는 엔티티)와 모양이 달라 고르지 않았다.

**Consequences**

- 좋은 점: 날짜를 바꿔 넣는 것만으로 결석, 7일차 다음 날, 같은 날 두 번 같은 경계를 순수 NUnit으로 확인할 수 있다.
- 좋은 점: 칸 표시가 `GetSlotState` 하나로 정해져 UI에 규칙이 들어가지 않는다.
- 단점: 엔티티가 바뀌는 객체라서 매니저 밖에서 `Attendance`를 직접 들고 바꾸지 않도록 지켜야 한다. 바깥에는 `IReadOnlyAttendance`만 준다.
- 단점: 모든 규칙 호출에 `today`를 넘겨야 해서 호출부가 길어진다.

### ADR-2. 오늘 날짜를 알려 주는 `IDateProvider`

**Context**

- 하루의 기준은 기기 시계의 날짜이고 자정에 바뀐다. 시계 조작은 이번에는 막지 않는다.
- 엔티티는 날짜를 인자로 받으므로(ADR-1) 누군가 오늘 날짜를 구해서 넘겨야 한다.

**Decision**

- `4.Domain`에 `IDateProvider`(`DateTime Today { get; }`)를 둔다.
- 구현 `DeviceDateProvider`도 `IDateProvider` 옆 `4.Domain`에 둔다. `DateTime.Today`(기기의 지역 시간 날짜)를 돌려주는 짧은 코드다.
- `AttendanceManager`가 `Awake`에서(`Instance != this` 검사 뒤) `DeviceDateProvider`를 만들어 `IDateProvider` 필드에 든다. 규칙 메서드를 부를 때마다 `Today`를 물어 넘긴다.

**Alternatives**

- 구현을 `5.Repository`에 둠: 5.Repository는 도메인 객체를 저장하고 불러오는 자리다. 기기 시계를 읽는 짧은 코드를 위해 `outgame.md`에 예외를 더할 일이 아니어서 고르지 않았다.
- 매니저가 `DateTime.Today`를 바로 읽음: 날짜를 얻는 곳이 매니저 코드 여러 군데에 흩어지고, 나중에 날짜의 출처를 바꿀 때 찾아 고칠 곳이 많아져 고르지 않았다.
- 엔티티가 `IDateProvider`를 받아 스스로 물음: 엔티티가 바깥 의존을 들게 되어 테스트 때마다 가짜 구현이 필요해지므로 고르지 않았다. 날짜 값을 넘기는 편이 단순하다.

**Consequences**

- 좋은 점: 날짜를 얻는 곳이 한 군데로 모이고, 규칙 문서를 고치지 않아도 된다.
- 단점: 4.Domain에 기기 시계를 읽는 구현이 하나 들어가서, 이 파일만은 순수 규칙이 아니다. 테스트는 `DeviceDateProvider`를 쓰지 않고 날짜 값을 직접 넣는다.
- 단점: 매니저가 `Awake`에서 구현을 직접 만들기 때문에 Play 중에 가짜 날짜로 바꿔 끼울 수 없다. 날짜를 바꿔 보는 확인은 EditMode 엔티티 테스트나 기기 시계로 한다.
- 참고: 서버가 날짜를 판정하게 바꿀 때는 이 인터페이스만 바꾸는 것으로 끝나지 않고, 수령 유스케이스가 서버 응답을 기다리게 바뀐다. 그래서 서버 전환은 이 결정의 기준으로 삼지 않았다.

### ADR-3. 보상 테이블 데이터 에셋

**Context**

- 보상 값은 코드에 두지 않고 데이터 에셋에 둔다(spec-fixed.md).
- 업그레이드는 `UpgradeSpec`과 `UpgradeSpecTableSO`로 같은 일을 하고 있다.

**Decision**

- `4.Domain`에 `[Serializable]` 클래스 `AttendanceReward`(`CurrencyType`, 수량 `double`)와 `AttendanceRewardTableSO`(`AttendanceReward` 목록)를 둔다.
- 에셋은 `Assets/07_Data/AttendanceRewardTable.asset` 하나이고, 목록의 순서가 일차다(0번째가 1일차).
- 표 검사는 `AttendanceRewardTableSO.Validate()`에 둔다. 줄이 7개가 아니거나, 수량이 0 이하이거나 유한하지 않거나, 재화 종류가 골드·젬이 아니면 무엇이 틀렸는지 적어 `InvalidOperationException`을 던진다.
- `AttendanceManager`는 `[SerializeField]`로 테이블을 받는다. `Awake`에서 테이블이 비어 있으면 예외를 던지고, 있으면 `Validate()`를 불러 틀린 표로 시작하지 않게 한다.
- 매니저는 `Currency GetReward(int day)`로 보상을 `Currency` 값 객체로 바꿔 내보낸다.
- 검사 규칙은 `Tests/Editor/Attendance/AttendanceRewardTableTests.cs`에서 EditMode로 확인한다. 테스트는 `ScriptableObject.CreateInstance`로 테이블을 만들고, `UpgradeTests.CreateSpec`처럼 직렬화 글자(`JsonUtility.FromJsonOverwrite`)로 private 필드를 채운다.

**Alternatives**

- 매니저 `Awake`에서 검사(`UpgradeManager` 방식): 검사가 `MonoBehaviour` 싱글톤 안에 있어 EditMode로 테스트하기 어려워서 고르지 않았다.
- 엔티티 `Attendance`가 검사: 엔티티는 받은 칸과 날짜만 다루고 보상 표는 모르는 편이 단순해서 고르지 않았다.
- 줄마다 `Day` 필드를 따로 둠: 순서와 숫자가 어긋나거나 겹칠 수 있어 검사할 것만 늘어나므로 고르지 않았다.
- 보상을 코드 상수로 둠: spec에서 금지해서 고르지 않았다.

**Consequences**

- 좋은 점: 업그레이드 테이블과 같은 모양이라 기획자가 Inspector에서 같은 방식으로 고친다.
- 좋은 점: 표 검사 규칙을 EditMode 테스트로 확인할 수 있다.
- 단점: 업그레이드는 매니저가, 출석은 테이블이 검사해서 검사 위치가 기능마다 다르다. 업그레이드를 같은 방식으로 맞추는 일은 범위 밖이다(4장).
- 단점: Inspector에서 줄 순서를 바꾸면 일차가 바뀐다. 이 실수는 검사로 막을 수 없다.

### ADR-4. 보상 수령 유스케이스와 매니저

**Context**

- 보상을 받으면 출석 기록과 재화가 함께 바뀐다. 매니저끼리는 서로 부르지 않는다(`outgame.md`).
- 업그레이드 구매는 `PurchaseUpgradeUseCase`가 `UpgradeManager`와 `CurrencyManager`를 함께 부른다.

**Decision**

- `3.Manager`의 `AttendanceManager : SingletonBehaviour<AttendanceManager>`가 `Attendance`를 든다. `Awake`에서 `Instance != this`면 불러오기를 건너뛴다.
- 매니저가 내보내는 것: `IReadOnlyAttendance Attendance`, `CanClaimToday`, `TodayDay`, `GetSlotState(day)`, `GetReward(day)`, `TryClaim()`, 변경 이벤트. 날짜가 필요한 값은 모두 매니저 안에서 `IDateProvider.Today`를 넘겨 계산한다.
- `TryClaim()`은 엔티티 수령에 성공하면 저장한 뒤 변경 이벤트를 낸다. `UpgradeManager.TryLevelUp`과 같은 순서다.
- `2.UseCase`의 `ClaimAttendanceRewardUseCase`
  - `CanExecute()`: `AttendanceManager.Instance.CanClaimToday`
  - `Execute()`: `CanExecute()`를 다시 확인하고, 오늘 일차의 보상을 읽은 뒤 `AttendanceManager.TryClaim()`이 성공했을 때만 `CurrencyManager.AddCurrency(보상)`를 부른다.
- 변경 이벤트는 `public event Action OnAttendanceChanged`로 한다. 출석은 바뀌는 종류가 하나뿐이라 `event Action<T>`에 담을 값이 없고, CLAUDE.md의 `OnXxxChanged` 규칙과 이름이 맞는다. 종류가 여럿인 업그레이드·재화와 달리 출석은 인자가 필요 없다.

**Alternatives**

- UI가 두 매니저를 직접 부름: UI가 규칙(수령 순서)을 알게 되어 고르지 않았다.
- `AttendanceManager`가 `CurrencyManager`를 부름: 매니저끼리 부르지 않는다는 규칙에 어긋나 고르지 않았다.

**Consequences**

- 좋은 점: 업그레이드 구매와 같은 흐름이라 읽고 검수하기 쉽다.
- 좋은 점: 수령에 실패하면 재화가 늘지 않는다.
- 단점: 출석 저장 뒤 재화 지급 전에 앱이 꺼지면 보상을 잃는다. 로컬 저장에서는 받아들이고, 서버 전환 때 유스케이스를 다시 설계한다.
- 단점: 유스케이스가 싱글톤을 바로 부르므로 유스케이스 자체는 EditMode로 테스트하지 않는다. 규칙은 엔티티 테스트로 확인한다.

### ADR-5. 계정별 저장 키와 기존 재화 데이터

**Context**

- 출석 기록과 재화(골드·젬)를 계정(이메일)별로 PlayerPrefs에 저장한다(spec-fixed.md).
- 지금 `PlayerPrefsCurrencyRepository`의 키는 `Currency_<종류>`라서 계정을 구분하지 않는다.
- 로그인한 이메일은 `AccountManager.Email`에 있다.

**Decision**

- `5.Repository`에 `IAttendanceRepository`(`Save(Attendance)`, `Load()`)와 `PlayerPrefsAttendanceRepository`를 둔다.
- 키에 이메일을 넣는다: 출석은 `Attendance_<이메일>_ClaimedCount`와 `Attendance_<이메일>_LastClaimDate`, 재화는 `<이메일>_Currency_<종류>`(이미 구현된 `PlayerPrefsCurrencyRepository`의 키 형식을 따른다).
- 날짜는 `yyyy-MM-dd` 문자열로 저장한다. 불러온 값이 깨졌으면(범위 밖, 날짜 파싱 실패, 칸 수와 날짜가 서로 맞지 않음) 처음 상태(0칸, 날짜 없음)로 바로잡는다.
- 잦은 저장이 아니므로 출석 저장도 `PlayerPrefs.Save`를 하지 않는 기존 방식을 따른다.
- 이메일은 유스케이스가 넘긴다. `2.UseCase`의 `LoadAttendanceUseCase`가 `AccountManager.Instance.Email`을 읽어 `AttendanceManager.Instance.Load(string email)`에 넘기고, 매니저는 받은 이메일로 `PlayerPrefsAttendanceRepository`를 만들어 기록을 불러온다. 매니저는 `AccountManager`를 부르지 않고, 저장소는 이메일을 생성자로만 받는다.
- `UI_AttendanceButton`이 `Start`에서 `LoadAttendanceUseCase`를 한 번 실행한다. 출석 창과 칸은 꺼진 채 시작해 버튼이 연 뒤에야 `Start`가 돌기 때문에, 기록을 불러온 뒤에 매니저를 읽는다.
- `Load`가 불리기 전에는 `AttendanceManager`가 처음 상태(0칸, 날짜 없음)를 들고, 저장하지 않는다.
- 기존 `Currency_<종류>` 값은 계정 키로 옮기지 않는다(4장). 새 키에 값이 없으면 0에서 시작한다.
- 로그인하지 않아 이메일이 없으면(`AccountManager.Email`이 `null`이거나 빈 문자열) `LoadAttendanceUseCase`가 `InvalidOperationException`을 던진다. 임시 키를 쓰지 않는다. 같은 규칙으로 `PlayerPrefsAttendanceRepository` 생성자도 빈 이메일을 예외로 막는다.

**Alternatives**

- 저장소 생성자에 이메일을 주입하고 매니저가 `Awake`에서 만들기: 매니저가 이메일을 얻으려면 `AccountManager`를 불러야 해서 매니저끼리 부르지 않는다는 규칙에 어긋나므로 고르지 않았다.
- `AccountManager`를 읽는 `IAccountProvider`를 4.Domain에 두기: 인터페이스가 하나 더 생기고, 이메일을 읽는 곳이 `Awake` 안으로 숨어 순서를 따라가기 어려워 고르지 않았다.
- 로그인하지 않았을 때 임시 키를 쓰기: 로그인 없이 쌓은 기록이 계정 데이터와 섞일 수 있어 고르지 않았다.
- 계정별 데이터를 JSON 하나로 묶어 `<이메일>` 키 하나에 저장: 재화와 업그레이드 저장소가 종류별 키를 쓰고 있어 모양이 달라지므로 고르지 않았다.
- 출석만 계정별, 재화는 그대로: spec-fixed.md에서 재화도 계정별로 바꾸기로 해서 고르지 않았다.

**Consequences**

- 좋은 점: 같은 기기에서 다른 계정으로 로그인해도 출석과 재화가 섞이지 않는다.
- 단점: 업그레이드 레벨은 여전히 계정 구분 없이 저장되어 계정마다 저장 방식이 다르다. 업그레이드를 바꾸는 일은 범위 밖이다(4장).
- 단점: 재화 저장소를 고치면 기존에 쌓은 골드·젬이 보이지 않고 0에서 다시 시작한다.
- 단점: 이메일을 넘기는 일이 `UI_AttendanceButton.Start`에 달려 있어, 버튼이 없는 화면에서 매니저를 읽으면 기록이 불러와지지 않은 처음 상태를 본다.
- 단점: 에디터에서 GameScene을 바로 재생하면 출석 버튼이 예외를 내고 기록을 불러오지 못한다. LoginScene에서 시작해야 한다.

### ADR-6. 파일, 폴더, 이름 구성

**Context**

- 우리는 업그레이드를 엔티티, 읽기 전용 인터페이스, 매니저, 유스케이스, 저장소로 만들어 봤다. 같은 모양이어야 받은 코드를 읽고 검수할 수 있다.
- 구조 후보는 A안(매니저가 판정), B안(엔티티와 날짜 인터페이스, 업그레이드와 같은 모양), C안(출석 서비스에 위임) 세 가지였다.

**Decision**

B안을 고른다. `outgame.md`의 폴더 규칙과 업그레이드의 이름 짓기를 따른다.

```
Assets/01_Script/
├─ Outgame/Attendance/
│  ├─ 2.UseCase/
│  │  ├─ ClaimAttendanceRewardUseCase.cs
│  │  └─ LoadAttendanceUseCase.cs
│  ├─ 3.Manager/
│  │  └─ AttendanceManager.cs
│  ├─ 4.Domain/
│  │  ├─ Attendance.cs
│  │  ├─ IReadOnlyAttendance.cs
│  │  ├─ AttendanceSlotState.cs
│  │  ├─ AttendanceReward.cs
│  │  ├─ AttendanceRewardTableSO.cs
│  │  ├─ IDateProvider.cs
│  │  └─ DeviceDateProvider.cs
│  └─ 5.Repository/
│     ├─ IAttendanceRepository.cs
│     └─ PlayerPrefsAttendanceRepository.cs
├─ UI/Attendance/
│  ├─ UI_AttendancePopup.cs
│  ├─ UI_AttendanceSlot.cs
│  └─ UI_AttendanceButton.cs
└─ Tests/Editor/Attendance/
   ├─ AttendanceTests.cs
   └─ AttendanceRewardTableTests.cs

Assets/07_Data/AttendanceRewardTable.asset
```

- `AttendanceManager`는 GameScene의 `--- Manager ---` 아래에 둔다.
- 재화를 계정별로 바꾸는 수정은 기존 `Outgame/Currency/5.Repository/PlayerPrefsCurrencyRepository.cs`에서 한다(ADR-5).

**Alternatives**

- A안(매니저가 판정): 파일은 가장 적지만 규칙이 매니저 안에 있어 EditMode 테스트가 어렵고, 규칙을 4.Domain에 두는 구조와 어긋나서 고르지 않았다.
- C안(출석 서비스에 위임): Account와 같은 모양이지만 Currency, Upgrade와 다르고, 규칙이 5.Repository 계층에 들어가 검수할 때 익숙한 모양이 아니어서 고르지 않았다.
- "나중에 서버로 바꾸기 쉬운가"는 기준으로 삼지 않았다. 서버가 날짜를 판정하게 되면 어느 안이든 수령 유스케이스를 서버 응답을 기다리게 바꿔야 하기 때문이다.

**Consequences**

- 좋은 점: 업그레이드 코드를 읽은 사람이 같은 순서로 출석 코드를 읽고 검수할 수 있다.
- 좋은 점: 날짜 규칙을 엔티티 테스트로 확인할 수 있다.
- 단점: 테스트를 빼고도 스크립트가 14개로 A안보다 많다. 출석처럼 상태가 작은 기능에는 무거운 편이다.
- 단점: 서버 전환 때는 유스케이스, 저장소, 날짜 공급을 다시 손봐야 한다. 이 구조가 서버 전환 비용을 줄여 주지는 않는다.

### ADR-7. 팝업 자동 열림, `RedDot`, 날짜 변경 알림

**Context**

- GameScene에 들어왔을 때 받을 보상이 있으면 출석 창을 자동으로 연다. `RedDot`은 받을 보상이 있을 때만 켠다(spec-fixed.md).
- UI는 `Update`에서 값을 다시 그리지 않고, 매니저 이벤트를 구독해 갱신한다(CLAUDE.md).
- 날짜는 시간이 흘러서 바뀌는데, 이것은 매니저 데이터가 바뀌는 사건이 아니어서 그대로 두면 이벤트가 나지 않는다.
- `UI_AttendancePopup.prefab`을 읽어 확인한 구성은 다음과 같다.

| 확인한 것 | 내용 |
| --- | --- |
| 칸 배치 | `Slot1`~`Slot6`은 `Window/Days` 아래, `Slot7`은 `Window` 바로 아래에 있고 자식 구성이 다르다(`Panel`, `ReadyGlow`, `FxRays`, `FxGlow`, `FxSparkle`) |
| 칸 공통 자식 | `Highlight`(`ReadyBg` 또는 `ReadyGlow`, `Sparkle`), `Day`, `Coin`, `Amount`, `Check`(`DoneCover`, `CheckIcon`) |
| 저장된 예시 상태 | `Slot1`은 `Check`가 켜져 있고 `Coin` 투명도가 0.52다. `Slot2`는 `Highlight`가 켜져 있다. 나머지 칸은 둘 다 꺼져 있다. |
| `Sparkle` | `Image` 하나뿐이고 Animator, Animation, ParticleSystem이 없다. 재생할 연출이 없는 정지 그림이다. |
| 켜져 있는 연출 | 팝업 루트 아래 `Confetti`, `Slot7`의 `FxRays`, `FxGlow`, `FxSparkle` |
| `Coin` 그림 | `UI_ic_gold`와 `UI_ic_gem` 두 가지가 예전 임시 보상(1·2·4·5일차 골드)대로 박혀 있어 새 보상 표와 맞지 않는다. |
| 버튼 | `ClaimButton`과 `CloseButton`은 `Button`만 있고 연결된 `OnClick`이 없다. |

**Decision**

- 앱으로 돌아올 때(`OnApplicationFocus(true)`) `AttendanceManager`가 날짜를 다시 확인하고, 마지막으로 확인한 날짜와 다르면 변경 이벤트를 한 번 낸다. 이 동작은 EditMode가 아니라 Play로 확인한다.
- `UI_AttendanceButton`(HUD에서 항상 켜져 있음)이 `RedDot`과 자동 열기를 맡는다. `[SerializeField]`로 `UI_AttendancePopup`을 받아 두고, `Start`에서 처음 상태를 그린 뒤 받을 보상이 있으면 팝업을 연다.
- `UI_AttendancePopup`은 `ClaimButton`, `CloseButton`, 칸 7개를 맡고, 수령은 `ClaimAttendanceRewardUseCase`에 맡긴다. 수령한 뒤에도 창은 열어 두고 `CloseButton`으로만 닫는다.
- `UI_AttendanceSlot` 하나로 일곱 칸을 모두 맡는다. 자식 구성이 다른 `Slot7`도 Inspector에서 자기 오브젝트를 연결해 같은 스크립트를 쓴다.
  - `GetSlotState`대로 `Highlight`와 `Check` 두 부모만 켜고 끈다. `ReadyBg`, `ReadyGlow`, `Sparkle`은 `Highlight`를 따라 보이고, 코드가 따로 만지지 않는다.
  - `Day`에는 "N일차", `Amount`에는 보상 수량을 적고, `Coin`은 `[SerializeField]`로 받은 골드·젬 그림 중 보상 종류에 맞는 것으로 바꾼다.
- 출석 화면 코드는 `Start`에서 프리팹에 켜져 있는 연출을 끈다. 팝업은 `Confetti`를, 칸은 `[SerializeField]`로 받은 연출 목록(`Slot7`의 `FxRays`, `FxGlow`, `FxSparkle`)을 끈다. 이어서 모든 칸을 지금 상태로 다시 그려 프리팹의 예시 상태를 덮어쓴다.
- `Sparkle`은 재생하지 않는다. 오늘 칸에서 `Highlight`와 함께 보이다가, 수령하면 그 칸이 바로 `Check`로 바뀐다.
- `Slot1`의 `Coin` 투명도 0.52는 코드에서 고치지 않고, Unity Editor에서 프리팹을 다른 칸과 같은 1로 맞춘다.
- 게임을 켠 채로 자정을 넘기는 경우는 따로 잡지 않는다. 다음 앱 복귀나 GameScene 재진입 때 반영된다(4장).

**Alternatives**

- 화면(UI)마다 앱 복귀를 감지: `RedDot`과 출석 창이 서로 다른 때에 바뀔 수 있어 고르지 않았다.
- UI가 `Update`에서 날짜를 매 프레임 확인: CLAUDE.md의 UI 규칙에 어긋나 고르지 않았다.
- 팝업이 스스로 자동으로 열림: 팝업 오브젝트는 처음에 꺼져 있어 `Start`가 돌지 않으므로 고르지 않았다.
- `Sparkle`에 애니메이션 클립을 새로 만들어 재생: `Assets/04_Animation`은 요청 없이 고치지 않으므로 고르지 않았다.
- 코루틴으로 `Sparkle`을 잠깐 보여 준 뒤 `Check`로 바꿈: 정지 그림을 잠깐 더 보여 줄 뿐이라 얻는 것보다 흐름이 복잡해져 고르지 않았다.
- 칸마다 다른 스크립트(`Slot7` 전용 등): 차이가 연결할 오브젝트뿐이라 고르지 않았다.
- 자정까지 기다리는 코루틴 타이머: 켠 채로 자정을 넘기는 드문 경우를 위해 타이머를 두는 것보다 앱 복귀 감지 하나로 두는 편이 단순해서 고르지 않았다.

**Consequences**

- 좋은 점: 날짜 변경도 다른 변경처럼 매니저 이벤트 하나로 `RedDot`과 출석 창에 같은 때에 전달된다.
- 좋은 점: HUD 버튼, 팝업, 칸의 책임이 프리팹 구조와 같은 단위로 나뉜다.
- 좋은 점: 프리팹에 남아 있던 예시 상태와 임시 아이콘이 코드가 처음 그릴 때 모두 덮어써진다.
- 단점: 수령할 때 눈에 띄는 연출이 없다. `Check`가 켜지는 것 말고는 손맛이 약하다.
- 단점: 앱 복귀 알림은 EditMode로 자동 확인할 수 없어 Play로 직접 확인해야 한다.
- 단점: 게임을 켠 채로 자정을 넘기면 앱 복귀나 재진입 전까지 `RedDot`이 켜지지 않는다.

## 4. Out of Scope

이번 출석 기능에 넣지 않는다. 구현하다가 있으면 좋겠다고 느껴져도 더하지 않는다.

### 규칙

| 항목 | 비고 |
| --- | --- |
| 젬 업그레이드 일괄 구매 | 7일차 보상을 크게 주는 이유일 뿐이다 |
| 서버 날짜 판정 | 서버로 바꿀 때 유스케이스를 다시 설계한다(ADR-2, ADR-6) |
| 시계를 앞으로 돌려 받는 것 막기, 마지막 실행 시각 기록으로 감지하기 | 뒤로 돌린 경우만 막는다(ADR-1) |
| 시계를 뒤로 돌렸을 때 안내 화면 | 경고 로그 한 줄만 남긴다(ADR-1) |
| 놓친 날 보상 보충, 몰아 받기 | 결석해도 진행만 유지한다 |
| 켠 채로 자정을 넘길 때 갱신(코루틴 타이머) | 앱 복귀와 재진입 때만 반영한다(ADR-7) |

### 연출과 화면

| 항목 | 비고 |
| --- | --- |
| `Sparkle` 애니메이션, 수령할 때 튀는 연출 | `Sparkle`은 `Highlight`와 함께 보이기만 한다(ADR-7) |
| `Confetti`, `FxRays`, `FxGlow`, `FxSparkle` 재생 | 시작할 때 끄기만 한다(ADR-7) |
| 수령 효과음 | |
| 골드·젬 숫자가 올라가는 연출, 아이콘이 HUD로 날아가는 연출 | HUD 값은 재화 변경 이벤트로 바로 바뀐다 |
| 팝업 열기·닫기 애니메이션 | |
| 배경을 눌러 닫기, 안드로이드 뒤로 가기로 닫기 | `CloseButton`으로만 닫는다 |
| `MessageText` 상태별 문구, 다음 보상까지 남은 시간 | 문구는 "오늘 출석 보상을 받으세요."로 고정이다 |
| 몇 바퀴째, 누적 출석일 표시 | 통계 화면은 프로젝트 범위 밖이다(CLAUDE.md) |
| `Day`, `Amount` 텍스트의 다국어 대응 | |

### 데이터와 저장

| 항목 | 비고 |
| --- | --- |
| 보상 테이블 전용 Inspector(7줄 고정, 일차 라벨) | 줄 수 검사만 한다(ADR-3) |
| 업그레이드 표 검사를 SO로 옮기기 | 출석만 SO가 검사한다(ADR-3) |
| 업그레이드 레벨의 계정별 저장 | 출석과 재화만 계정별로 저장한다(ADR-5) |
| 기존 `Currency_<종류>` 값을 계정 키로 옮기기 | 기존 잔액은 0에서 다시 시작한다(ADR-5) |
| 수령 뒤 `PlayerPrefs.Save` 바로 호출 | 기존 저장소처럼 종료할 때 쓰게 둔다 |
| 출석 저장과 재화 지급을 한 번에 묶기, 실패 시 되돌리기 | 앱이 꺼질 때의 보상 유실은 받아들인다(ADR-4) |

### 테스트와 도구

| 항목 | 비고 |
| --- | --- |
| Play 중 날짜를 바꾸는 디버그 메뉴, 가짜 `IDateProvider` 주입 | 도구를 넣지 않고, Play에서 기기 날짜를 바꿔 확인한다 |
| 출석 초기화 치트 | |
| 유스케이스와 매니저의 EditMode 테스트(싱글톤 대체) | 규칙은 엔티티와 보상 테이블 테스트로 확인한다(ADR-4) |

### 계정과 기타

| 항목 | 비고 |
| --- | --- |
| 로그아웃 버튼, 계정을 바꿀 때 매니저 다시 불러오기 | 매니저는 GameScene에 들어올 때 한 번 불러온다 |
| 출석 로컬 푸시 알림 | |
