# 이슈 2. 가득 차면 피버가 시작하고 10초 뒤 끝난다

- 기준: [issues.md](issues.md) 이슈 2, [prd.md](prd.md) ADR-1, ADR-2, ADR-7
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 루프)

## 시그니처

이슈 1에서 만든 `Fever`, `IReadOnlyFever`, `FeverManager`, `UI_FeverGauge`에 더하는 멤버만 적는다. 이미 있는 멤버는 [issue-1.md](issue-1.md)를 따른다.

### `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs`
```csharp
public interface IReadOnlyFever
{
    float GaugeRatio { get; }   // 0~1 (이슈 1). 피버 중이면 1
    bool IsFever { get; }       // 피버 중이면 true
}
```

### `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs`
```csharp
public class Fever : IReadOnlyFever
{
    private int _pressCount;
    private float _remainingTime;                    // 피버 남은 시간, 피버가 아니면 0

    public float GaugeRatio { get; }                 // 피버 중이면 1, 아니면 _pressCount ÷ PressesToFull
    public bool IsFever { get; }                     // _remainingTime > 0
    public bool AddPress();                          // 피버 중이면 false. 아니면 횟수를 올리고 true, 가득 차면 피버 시작
    public bool Tick(float deltaTime);               // 피버가 끝난 순간에만 true
}
```

### `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs`
```csharp
public class FeverManager : SingletonBehaviour<FeverManager>
{
    private void Update();    // Fever.Tick(Time.deltaTime)이 true면 OnFeverChanged
    // AddPress()는 이슈 1 그대로: Fever.AddPress()가 true면 OnFeverChanged (30번째 누름의 피버 시작도 여기서 알린다)
}
```

### `Assets/01_Script/UI/Fever/UI_FeverGauge.cs`
```csharp
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Sprite _normalFillSprite;   // Main_FeverGaugeFill
    [SerializeField] private Sprite _feverFillSprite;    // FeverGaugeFill_Fever

    private void Refresh();   // 피버 중: Fill 가득+피버 스프라이트, Percent "FEVER", Banner 켜기 / 아니면 이슈 1 그대로+평소 스프라이트, Banner 끄기
}
```

### 실패하는 경우
| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Fever.AddPress` | 피버 중 | `false`, 상태 그대로(`GaugeRatio` 1) |
| `Fever.Tick` | 피버가 아님 | `false`, 상태 그대로 |
| `Fever.Tick` | 피버 중이고 남은 시간이 아직 0보다 큼 | `false`, 피버 계속 |

예외를 던지는 실패는 없다.

### 이 이슈에서 만들지 않는 것
- `DamageMultiplier`, `Capybara.Hit`의 배수 곱하기 — 이슈 3에서
- 피버 사운드, 카메라 흔들기, 배너 애니메이션, `Fill` 보간 — Out of Scope

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (이슈 1의 파일에 더한다)

기본 값: 누름 30, 시간 10, 배수 2. 「피버 중」은 `AddPress()`를 30번 부른 상태다.

### Fever.AddPress
- [x] [정상] [이미 동작] `Fever.AddPress` — 처음 상태에서 30번 부르면 30번째에 true를 돌려준다
- [x] [정상] `Fever.AddPress` — 처음 상태에서 30번 부르면 `IsFever`가 true다
- [x] [정상] [이미 동작] `Fever.GaugeRatio` — 처음 상태에서 30번 부르면 1이다
- [x] [경계] [이미 동작] `Fever.IsFever` — 처음 상태에서 29번 부르면 false다
- [x] [경계] `Fever.AddPress` — 피버 중에 부르면 false를 돌려준다
- [x] [경계] `Fever.GaugeRatio` — 피버 중에 `AddPress()`를 부르면 1로 그대로다
- [x] [경계] `Fever.AddPress` — 피버 중에 30번 더 누르고 피버가 끝나면(`Tick(10f)`) `GaugeRatio`는 0이다(누름이 모이지 않았다)
- [x] [경계] `Fever.IsFever` — 피버가 끝난 뒤 29번 누르면 false다
- [x] [경계] `Fever.AddPress` — 피버가 끝난 뒤 30번 누르면 30번째에 true를 돌려주고 `IsFever`가 다시 true다
- [x] [경계] `Fever.GaugeRatio` — 피버가 끝난 뒤 `AddPress()`를 부르면 1/30부터 다시 찬다

### Fever.Tick
- [x] [정상] `Fever.Tick` — 피버 중에 `Tick(10f)`를 부르면 true를 돌려준다
- [x] [정상] `Fever.IsFever` — 피버 중에 `Tick(10f)`를 부르면 false가 된다
- [x] [정상] `Fever.GaugeRatio` — 피버 중에 `Tick(10f)`를 부르면 0이 된다
- [x] [경계] `Fever.Tick` — 피버 중에 `Tick(9.9f)`를 부르면 false를 돌려준다
- [x] [경계] `Fever.IsFever` — 피버 중에 `Tick(9.9f)`를 부르면 true로 그대로다
- [x] [경계] `Fever.Tick` — 피버 중에 `Tick(4f)`를 두 번 부르면 두 번 모두 false다
- [x] [경계] `Fever.Tick` — 피버 중에 `Tick(4f)`를 두 번 부른 뒤 `Tick(2f)`를 부르면 true를 돌려준다
- [x] [경계] `Fever.IsFever` — 피버 중에 `Tick(4f)`, `Tick(4f)`, `Tick(2f)`를 부르면 false가 된다
- [x] [경계] `Fever.Tick` — 피버가 끝난 직후 `Tick(1f)`를 한 번 더 부르면 false다(끝났다는 알림이 한 번뿐이다)
- [x] [예외] [이미 동작] `Fever.Tick` — 피버가 아닌 상태에서 `Tick(5f)`를 부르면 false를 돌려준다
- [x] [예외] [이미 동작] `Fever.GaugeRatio` — 15번 누른 피버가 아닌 상태에서 `Tick(5f)`를 부르면 0.5로 그대로다

## 완료 조건 대조

| 완료 조건(EditMode) | 시나리오 |
| --- | --- |
| 처음 상태에서 `AddPress()` 30번이면 30번째 true, `IsFever` true, `GaugeRatio` 1 | `Fever.AddPress` [정상] 30번째 true / `Fever.AddPress` [정상] `IsFever` true / `Fever.GaugeRatio` [정상] 1 |
| 29번 부른 `Fever`의 `IsFever`는 false | `Fever.IsFever` [경계] [이미 동작] 29번이면 false |
| 피버 중 `AddPress()`는 false, `GaugeRatio` 1 그대로, 끝난 뒤 30번을 더 눌러야 다시 피버 | `Fever.AddPress` [경계] 피버 중 false / `Fever.GaugeRatio` [경계] 1 그대로 / `Fever.AddPress` [경계] 피버 중 30번 더 눌러도 끝나면 0 / `Fever.IsFever` [경계] 끝난 뒤 29번이면 false / `Fever.AddPress` [경계] 끝난 뒤 30번째에 true |
| 피버 중 `Tick(9.9f)`는 false, `IsFever` true | `Fever.Tick` [경계] 9.9f false / `Fever.IsFever` [경계] 9.9f true |
| 피버 중 `Tick(10f)`는 true, `IsFever` false, `GaugeRatio` 0 | `Fever.Tick` [정상] true / `Fever.IsFever` [정상] false / `Fever.GaugeRatio` [정상] 0 |
| `Tick(4f)` 두 번 뒤 `Tick(2f)`면 마지막에 true, 피버 끝남 | `Fever.Tick` [경계] 4f 두 번 false / `Fever.Tick` [경계] 2f에 true / `Fever.IsFever` [경계] 끝남 |
| 피버가 아닌 `Fever`에 `Tick(5f)`면 false, `GaugeRatio` 그대로 | `Fever.Tick` [예외] [이미 동작] false / `Fever.GaugeRatio` [예외] [이미 동작] 0.5 그대로 |
| 피버가 끝난 `Fever`에 `AddPress()`면 1/30부터 다시 | `Fever.GaugeRatio` [경계] 끝난 뒤 1/30부터 |
| (완료 조건 없음, 시그니처의 실패하는 경우에서 나옴) | `Fever.Tick` [경계] 끝난 직후 다시 `Tick`이면 false |

`FeverManager.Update`와 `UI_FeverGauge`는 싱글톤·MonoBehaviour라 EditMode로 확인하지 않고 Play로 확인한다.

## Play로 확인

issues.md 이슈 2에서 옮겨 온 것이다. 구현 뒤 Play 모드에서 확인한다.

- [ ] Given 게이지가 29번 찬 상태에서, When 카피바라를 한 번 더 누르면, Then `Banner`가 켜지고 `Percent`가 `FEVER`로 바뀌며 `Fill`이 가득 차고 피버용 스프라이트로 바뀐다.
- [ ] Given 피버 중일 때, When 카피바라를 계속 누르면, Then 표시가 그대로이고 10초 뒤 피버가 끝난다.
- [ ] Given 피버가 끝났을 때, When 화면을 보면, Then `Banner`가 꺼지고 `Percent`가 `0%`이며 `Fill`이 비고 원래 스프라이트로 돌아와 있다.
- [ ] Given 피버가 끝난 뒤, When 카피바라를 30번 더 누르면, Then 다시 피버가 시작한다.
- [ ] Given 피버 중일 때, When 아무것도 누르지 않고 10초를 기다리면, Then 피버가 스스로 끝난다.

## 자율 루프 STOP

- 2026-12-08 [Red] 「이미 동작」으로 표시하지 않았는데 처음부터 통과한 테스트 2개: `AddPress_처음_상태에서_30번_부르면_30번째에_true를_돌려준다`, `GaugeRatio_처음_상태에서_30번_부르면_1이다` — 이슈 1의 `Fever`가 30번째 누름도 횟수를 올리고 true를 돌려주어 `GaugeRatio`가 1이 되기 때문이다. 시나리오 73·75줄에 `[이미 동작]`을 붙였고(사용자 승인) Green부터 이어서 돌린다.
