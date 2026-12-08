# 이슈 1. 출석 창을 열어 7일 보상 보기

- 기준: [issues.md](issues.md) 이슈 1, [prd.md](prd.md) ADR-3, ADR-6, ADR-7
- 상태: 시그니처 승인됨 / 시나리오 승인됨

## 시그니처

### `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs`

```csharp
// 출석 한 칸의 보상 기획 값 (Inspector에서 넣고 코드에서는 읽기만 한다)
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public CurrencyType Type => _type;
    public double Amount => _amount;
}
```

### `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs`

```csharp
// 1~7일차 출석 보상 목록을 담는 테이블 에셋 (목록 순서가 일차다)
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    // 표가 7줄이고 줄마다 종류와 수량이 맞는지 확인하고, 틀리면 InvalidOperationException을 던진다
    public void Validate() { }

    // day일차(1~7)의 보상을 Currency로 돌려준다
    public Currency GetReward(int day) { }
}
```

### `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs`

```csharp
// 출석 보상 표를 들고, 일차별 보상을 내보내는 매니저 (이슈 1 범위)
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // base.Awake() → Instance != this면 건너뜀 → 표가 비었으면 예외 → _rewardTable.Validate()
    protected override void Awake() { }

    // day일차의 보상을 돌려준다 (표의 GetReward에 맡긴다)
    public Currency GetReward(int day) { }
}
```

### `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs`

```csharp
// HUD의 출석 버튼: 누르면 출석 창을 연다
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start() { }               // 버튼 클릭 구독
    private void OnButtonClicked() { }     // _popup.Open()
}
```

### `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs`

```csharp
// 출석 창: 열고 닫으며, 시작할 때 켜져 있는 연출을 끈다
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject _confetti;

    // 창을 켠다 (처음 켜질 때 Start가 돈다)
    public void Open() { }

    private void Start() { }                // _confetti 끄기, _claimButton 비활성, 닫기 버튼 구독
    private void OnCloseButtonClicked() { } // 창을 끈다
}
```

### `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs`

```csharp
// 출석 창의 한 칸: 일차, 보상 수량, 재화 아이콘을 그린다
public class UI_AttendanceSlot : MonoBehaviour
{
    private const string DayTextFormat = "{0}일차";

    [SerializeField] private int _day;                     // 1~7
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject[] _effects;        // Slot7: FxRays, FxGlow, FxSparkle

    private void Start() { }  // 연출·Highlight·Check 끄기 → GetReward(_day)로 글자와 아이콘 그리기
}
```

- 수량은 게임 전체 형식인 `Currency.ToFormattedString()`으로 적는다. 3일차 골드 1,000,000은 "1.00M"으로 보인다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `AttendanceRewardTableSO.Validate` | 줄이 7개가 아님 | `InvalidOperationException` "출석 보상 표는 7줄이어야 합니다. (현재 N줄)" |
| `AttendanceRewardTableSO.Validate` | 어떤 줄의 종류가 `Count`이거나 정의되지 않은 값 | `InvalidOperationException` "N일차: 정의되지 않은 재화 종류입니다. (현재 X)" |
| `AttendanceRewardTableSO.Validate` | 어떤 줄의 수량이 0 이하, NaN, 무한대 | `InvalidOperationException` "N일차: 수량은 0보다 큰 유한한 수여야 합니다. (현재 X)" |
| `AttendanceRewardTableSO.GetReward` | `day`가 1보다 작거나 7보다 큼 | `ArgumentOutOfRangeException` |
| `AttendanceRewardTableSO.GetReward` | `Validate`를 통과하지 않은 줄 | `Currency` 생성자가 `ArgumentOutOfRangeException`을 던진다(`Validate` 통과를 전제로 한다) |
| `AttendanceManager.Awake` | `_rewardTable`이 비어 있음 | `InvalidOperationException` "AttendanceManager에 AttendanceRewardTableSO가 연결되지 않았습니다." |
| `AttendanceManager.Awake` | 표가 `Validate`에 걸림 | `Validate`의 예외가 그대로 나간다 |
| `AttendanceManager.GetReward` | `day` 범위 밖 | 표의 `ArgumentOutOfRangeException`이 그대로 나간다 |

### 이 이슈에서 만들지 않는 것

- `AttendanceManager`의 `CanClaimToday`, `TodayDay`, `GetSlotState`, `TryClaim`, 변경 이벤트 — 이슈 2에서
- `Attendance` 엔티티, `IReadOnlyAttendance`, `AttendanceSlotState`, `IDateProvider`, `DeviceDateProvider` — 이슈 2에서
- 팝업의 `ClaimButton` 수령 연결, 칸의 상태별 `Highlight`·`Check` 표시 — 이슈 2에서
- 기록 저장(`IAttendanceRepository`) — 이슈 3에서
- `UI_AttendanceButton`의 `RedDot`과 자동 열기 — 이슈 4에서
- `OnApplicationFocus` 날짜 확인 — 이슈 5에서

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`

- 기획 표: 1일차 젬 10, 2일차 젬 20, 3일차 골드 1,000,000, 4일차 젬 50, 5일차 젬 100, 6일차 젬 500, 7일차 젬 1000
- `AttendanceManager`와 UI는 MonoBehaviour라 시나리오로 만들지 않고 「Play로 확인」에서 확인한다.

### AttendanceReward

- [x] [정상] `AttendanceReward.Type`, `AttendanceReward.Amount` — 직렬화 값이 젬 10인 줄이면 `Type`은 `Gem`, `Amount`는 10이다

### AttendanceRewardTableSO.Validate

- [x] [정상] `AttendanceRewardTableSO.Validate` — 기획 표 7줄이면 예외를 던지지 않는다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 줄이 0개이면 `InvalidOperationException`을 던진다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 7줄 중 한 줄의 수량이 0보다 큰 아주 작은 값(`1e-300`, JsonUtility가 `double.Epsilon`을 0으로 읽어 대신 씀)이면 예외를 던지지 않는다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 7줄 중 한 줄의 수량이 `double.MaxValue`이면 예외를 던지지 않는다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 줄이 6개이면 `InvalidOperationException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 줄이 8개이면 `InvalidOperationException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 3일차 수량이 0이면 메시지에 "3일차"가 들어간 `InvalidOperationException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 3일차 수량이 -1이면 메시지에 "3일차"가 들어간 `InvalidOperationException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 3일차 수량이 `double.PositiveInfinity`이면 메시지에 "3일차"가 들어간 `InvalidOperationException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 3일차 수량이 `double.NaN`이면 메시지에 "3일차"가 들어간 `InvalidOperationException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 5일차 종류가 `CurrencyType.Count`이면 메시지에 "5일차"가 들어간 `InvalidOperationException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 5일차 종류가 정의되지 않은 값(99)이면 메시지에 "5일차"가 들어간 `InvalidOperationException`을 던진다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 마지막 줄인 7일차 수량이 0이면 메시지에 "7일차"가 들어간 `InvalidOperationException`을 던진다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 첫 줄인 1일차 종류가 `CurrencyType.Count`이면 메시지에 "1일차"가 들어간 `InvalidOperationException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 3일차 수량이 `double.NegativeInfinity`이면 메시지에 "3일차"가 들어간 `InvalidOperationException`을 던진다

### AttendanceRewardTableSO.GetReward

- [x] [정상] `AttendanceRewardTableSO.GetReward` — 기획 표에서 1일차를 물으면 젬 10인 `Currency`를 돌려준다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 기획 표에서 3일차를 물으면 골드 1,000,000인 `Currency`를 돌려준다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 기획 표에서 2일차를 물으면 젬 20인 `Currency`를 돌려준다
- [x] [경계] `AttendanceRewardTableSO.GetReward` — 기획 표에서 마지막 칸인 7일차를 물으면 젬 1000인 `Currency`를 돌려준다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — 0일차를 물으면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — 8일차를 물으면 `ArgumentOutOfRangeException`을 던진다

## 완료 조건 대조

| 완료 조건(EditMode) | 시나리오 |
| --- | --- |
| Given 골드·젬 수량이 모두 0보다 큰 7줄 표가 있을 때, When `Validate()`를 부르면, Then 예외가 나지 않는다. | `Validate` [정상] 기획 표 7줄 |
| Given 6줄이나 8줄인 표가 있을 때, When `Validate()`를 부르면, Then 줄 수가 틀렸다는 `InvalidOperationException`이 난다. | `Validate` [예외] 6줄, [예외] 8줄 |
| Given 수량이 0, 음수, 무한대인 줄이 있는 표가 있을 때, When `Validate()`를 부르면, Then 몇 번째 줄이 틀렸는지 적은 `InvalidOperationException`이 난다. | `Validate` [예외] 수량 0, [예외] 수량 -1, [예외] 수량 무한대 |
| Given 재화 종류가 골드·젬이 아닌(`CurrencyType.Count`) 줄이 있는 표가 있을 때, When `Validate()`를 부르면, Then `InvalidOperationException`이 난다. | `Validate` [예외] 종류 `Count` |
| 완료 조건 없음(시그니처의 실패하는 경우에서 나옴) | `Validate` [예외] 수량 NaN, [예외] 종류 99, `GetReward` [예외] 0일차, [예외] 8일차 |
| 완료 조건 없음(경계값에서 나옴) | `Validate` [경계] 0줄, [경계] `1e-300`, [경계] `double.MaxValue`, `GetReward` [경계] 7일차 |
| 완료 조건 없음(시그니처의 공개 멤버에서 나옴) | `AttendanceReward` [정상], `GetReward` [정상] 1일차, [정상] 2일차, [정상] 3일차 |
| 완료 조건 없음(ac-verifier 검증에서 더함: 첫·마지막 줄 위치, 음의 무한대) | `Validate` [경계] 7일차 수량 0, [경계] 1일차 종류 `Count`, [예외] 수량 음의 무한대 |

## Play로 확인

issues.md 이슈 1에서 옮겨 온 것이다. 구현 뒤 Play 모드에서 확인한다.

- [ ] Given GameScene을 재생한 상태에서, When HUD의 `AttendanceButton`을 누르면, Then 출석 창이 열리고 일곱 칸에 "1일차"~"7일차"와 표의 수량이 보인다.
- [ ] Given 열린 출석 창에서, When 칸의 아이콘을 보면, Then 3일차만 골드 아이콘이고 나머지는 젬 아이콘이다.
- [ ] Given 열린 출석 창에서, When 화면을 보면, Then `Confetti`, `FxRays`, `FxGlow`, `FxSparkle`이 보이지 않는다. 어느 칸에도 `Highlight`와 `Check`가 켜져 있지 않고, `ClaimButton`은 비활성이다.
- [ ] Given 열린 출석 창에서, When `CloseButton`을 누르면, Then 창이 닫힌다.
- [ ] Given `AttendanceManager`에 테이블이 연결되지 않았거나 7줄이 아닐 때, When GameScene을 재생하면, Then Console에 무엇이 틀렸는지 적은 예외가 난다.
- [ ] Given 1080×2400 세로 화면에서, When 출석 창을 열면, Then 글자가 `LilitaOne SDF` 또는 `ONE-Mobile-POP SDF`로 칸 안에 들어간다.
