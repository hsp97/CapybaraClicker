# 이슈 1. 손으로 누르면 피버 게이지가 찬다

- 기준: [issues.md](issues.md) 이슈 1, [prd.md](prd.md) ADR-1, ADR-3, ADR-4, ADR-5, ADR-6, ADR-7
- 상태: 시그니처 승인됨 / 시나리오 승인됨

## 시그니처

### `Assets/01_Script/Outgame/Fever/4.Domain/FeverSpec.cs`
```csharp
// 피버 기획 값 (Inspector에서 넣고 코드에서는 읽기만 한다)
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _pressesToFull;
    [SerializeField] private float _durationSeconds;
    [SerializeField] private double _damageMultiplier;

    public int PressesToFull => _pressesToFull;
    public float DurationSeconds => _durationSeconds;
    public double DamageMultiplier => _damageMultiplier;

    public FeverSpec(int pressesToFull, float durationSeconds, double damageMultiplier);
}
```

### `Assets/01_Script/Outgame/Fever/4.Domain/FeverSpecSO.cs`
```csharp
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec;
    public FeverSpec Spec => _spec;
}
```

### `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs`
```csharp
public interface IReadOnlyFever
{
    float GaugeRatio { get; }   // 0~1
}
```

### `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs`
```csharp
public class Fever : IReadOnlyFever
{
    public float GaugeRatio { get; }                 // _pressCount ÷ PressesToFull
    public Fever(FeverSpec spec);                    // 잘못된 값은 예외
    public bool AddPress();                          // 횟수를 하나 올리고 true
}
```

### `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs`
```csharp
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _specTable;

    public IReadOnlyFever Current { get; }
    public event Action OnFeverChanged;

    protected override void Awake();    // base.Awake(), Instance != this면 건너뜀, 에셋이 비면 예외, Fever 생성
    public void AddPress();             // Fever.AddPress()가 true면 이벤트
}
```

### `Assets/01_Script/UI/Fever/UI_FeverGauge.cs`
```csharp
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _percent;
    [SerializeField] private GameObject _banner;

    private void Start();        // 구독, 첫 그리기(Banner 끄기)
    private void Refresh();     // fillAmount = GaugeRatio, Percent = 버림 퍼센트
    private void OnDestroy();   // 매니저가 남아 있으면 구독 해제
}
```

### 수정: `Assets/01_Script/Ingame/Capybara/Capybara.cs`
`Hit`에서 골드를 더한 뒤 `clickType == ClickType.Manual`이면 `FeverManager.Instance.AddPress()`를 부른다(사용자가 수정을 승인함). 배수 곱하기는 이슈 3이다.

### 실패하는 경우
| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Fever(spec)` | `spec`이 null | `ArgumentNullException` |
| `Fever(spec)` | `PressesToFull < 1` | `ArgumentException`(현재 값 표시) |
| `Fever(spec)` | `DurationSeconds`가 0 이하, NaN, 무한대 | `ArgumentException` |
| `Fever(spec)` | `DamageMultiplier`가 1 미만, NaN, 무한대 | `ArgumentException` |
| `FeverManager.Awake` | `_specTable`이 null | `InvalidOperationException` |

### 이 이슈에서 만들지 않는 것
- `IsFever`, `Tick`, `DamageMultiplier`, `FeverManager.Update`, 피버용 스프라이트·`FEVER`·`Banner` 켜기 — 이슈 2, 3에서
- `Fever`가 가득 찬(30번째) 뒤 `AddPress()`가 하는 일 — 이슈 2에서. 이 이슈의 시나리오는 29번까지만 다룬다.

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`

기본 값: 누름 30, 시간 10, 배수 2.

### Fever
- [ ] [정상] `Fever.GaugeRatio` — 처음 만든 상태면 0이다
- [ ] [정상] `Fever.AddPress` — 처음 상태에서 한 번 부르면 true를 돌려주고 `GaugeRatio`는 1/30이다
- [ ] [정상] `Fever.AddPress` — 처음 상태에서 15번 부르면 `GaugeRatio`는 0.5다
- [ ] [경계] `Fever.AddPress` — 처음 상태에서 29번 부르면 `GaugeRatio`는 29/30이다
- [ ] [경계] `Fever.AddPress` — 처음 상태에서 29번 부르면 매번 true를 돌려준다
- [ ] [경계] `Fever.GaugeRatio` — 누름 60인 값으로 한 번 부르면 `GaugeRatio`는 1/60이다(비율이 기획 값을 따른다)
- [ ] [경계] `Fever` 생성자 — 누름 1, 시간 0.01, 배수 1인 가장 작은 값은 예외 없이 만들어진다
- [ ] [예외] `Fever` 생성자 — `spec`이 null이면 `ArgumentNullException`이다
- [ ] [예외] `Fever` 생성자 — 누름 0이면 `ArgumentException`이다
- [ ] [예외] `Fever` 생성자 — 누름이 음수(-1)이면 `ArgumentException`이다
- [ ] [예외] `Fever` 생성자 — 시간 0이면 `ArgumentException`이다
- [ ] [예외] `Fever` 생성자 — 시간이 음수(-1)이면 `ArgumentException`이다
- [ ] [예외] `Fever` 생성자 — 시간이 NaN이면 `ArgumentException`이다
- [ ] [예외] `Fever` 생성자 — 시간이 무한대이면 `ArgumentException`이다
- [ ] [예외] `Fever` 생성자 — 배수 0.9이면 `ArgumentException`이다
- [ ] [예외] `Fever` 생성자 — 배수가 NaN이면 `ArgumentException`이다
- [ ] [예외] `Fever` 생성자 — 배수가 무한대이면 `ArgumentException`이다

## 완료 조건 대조

| 완료 조건(EditMode) | 시나리오 |
| --- | --- |
| Given 누름 30·시간 10·배수 2인 `Fever`가 있을 때, When 처음 상태를 보면, Then `GaugeRatio`는 0이다 | `Fever.GaugeRatio` [정상] 처음 만든 상태면 0이다 |
| Given 처음 상태일 때, When `AddPress()`를 한 번 부르면, Then true이고 `GaugeRatio`는 1/30이다 | `Fever.AddPress` [정상] 한 번 부르면 true, 1/30 |
| Given 처음 상태일 때, When 15번 부르면, Then 0.5다 | `Fever.AddPress` [정상] 15번이면 0.5 |
| Given 처음 상태일 때, When 29번 부르면, Then 29/30이다 | `Fever.AddPress` [경계] 29번이면 29/30 |
| Given 누름 횟수가 1보다 작거나 시간이 0 이하이거나 배수가 1보다 작은 값일 때, When `Fever`를 만들면, Then `ArgumentException` 계열 예외가 난다 | `Fever` 생성자 [예외] 8개(누름 0·-1, 시간 0·-1·NaN·무한대, 배수 0.9·NaN·무한대 중 해당 항목) |
| (완료 조건 없음, 시그니처의 실패하는 경우에서 나옴) | `Fever` 생성자 [예외] `spec`이 null |
| (완료 조건 없음, 시그니처의 실패하는 경우에서 나옴) | `Fever.AddPress` [경계] 29번 모두 true, 누름 60인 값, 가장 작은 값은 예외 없음 |

`FeverManager.Awake`의 `_specTable` null 예외는 싱글톤이라 EditMode로 확인하지 않고 Play로 확인한다(Out of Scope).

## Play로 확인

issues.md 이슈 1에서 옮겨 온 것이다. 구현 뒤 Play 모드에서 확인한다.

- [ ] Given GameScene을 재생한 상태에서, When 화면을 보면, Then HUD의 `TopBar` 아래 가운데에 `UI_FeverGauge`가 보이고, `Fill`은 비어 있고 `Percent`는 `0%`이며 `Banner`는 꺼져 있다(프리팹의 샘플 값이 덮어써진다).
- [ ] Given 게이지가 0일 때, When 카피바라를 손으로 한 번 누르면, Then `Percent`가 `3%`로, `Fill`이 1/30만큼 늘어난다.
- [ ] Given 게이지가 0일 때, When 카피바라를 손으로 15번 누르면, Then `Percent`가 `50%`다.
- [ ] Given 게이지가 차 있을 때, When 오리가 자동 공격을 하면, Then 게이지가 늘지 않는다.
- [ ] Given 게이지가 차 있을 때, When 카피바라가 아닌 빈 곳을 누르면, Then 게이지가 늘지 않는다.
- [ ] Given 게이지가 차 있을 때, When 누르지 않고 기다리면, Then 게이지가 줄지 않는다.
- [ ] Given `FeverManager`에 `FeverSpec.asset`이 연결되지 않았을 때, When GameScene을 재생하면, Then Console에 무엇이 비었는지 적은 예외가 난다.
- [ ] Given 1080×2400 세로 화면에서, When 게이지를 보면, Then `TopBar`와 겹치지 않고 글자가 칸 안에 들어간다.
