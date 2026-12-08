# 이슈 3. 피버 중 대미지가 두 배가 된다

- 기준: [issues.md](issues.md) 이슈 3, [prd.md](prd.md) ADR-1, ADR-4
- 상태: 시그니처 승인됨 / 시나리오 승인됨 (자율 루프)

## 시그니처

이슈 1·2에서 만든 `Fever`, `IReadOnlyFever`, `FeverManager`에 더하는 멤버만 적는다. 이미 있는 멤버는 [issue-1.md](issue-1.md), [issue-2.md](issue-2.md)를 따른다.

### `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs`
```csharp
public interface IReadOnlyFever
{
    float GaugeRatio { get; }          // 이슈 1
    bool IsFever { get; }              // 이슈 2
    double DamageMultiplier { get; }   // 피버 중이면 FeverSpec.DamageMultiplier, 아니면 1
}
```

### `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs`
```csharp
public class Fever : IReadOnlyFever
{
    public double DamageMultiplier { get; }   // 식 본문: IsFever ? _spec.DamageMultiplier : 1.0
}
```

### `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs`
새 멤버를 만들지 않는다. 이슈 1에서 만든 `IReadOnlyFever Current`가 `IReadOnlyFever.DamageMultiplier`를 이미 내보내므로 `FeverManager.Instance.Current.DamageMultiplier`로 읽는다.

### 수정: `Assets/01_Script/Ingame/Capybara/Capybara.cs`
`Hit`의 순서를 아래로 바꾼다(사용자가 `Hit` 수정을 승인했고 이슈 1 수정과 같은 범위다).

1. `damage`에 `FeverManager.Instance.Current.DamageMultiplier`를 곱한다.
2. 곱한 값으로 골드를 더한다.
3. `clickType == ClickType.Manual`이면 `FeverManager.Instance.AddPress()`를 부른다.
4. 곱한 값으로 `ClickInfo`를 만들어 피드백에 넘긴다.

배수는 `AddPress()` 앞에서 읽으므로 게이지를 가득 채우는 클릭은 일반 대미지다(ADR-4). `Clicker`, `AutoClicker`는 고치지 않는다.

### 실패하는 경우
| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Fever.DamageMultiplier` | 피버가 아님 | `1` |

예외를 던지는 실패는 없다. 잘못된 배수(1 미만, NaN, 무한대)는 이슈 1의 `Fever` 생성자가 이미 막는다.

### 이 이슈에서 만들지 않는 것
- `FeverManager.DamageMultiplier` 같은 별도 읽기 멤버 — `Current`로 충분해서 만들지 않는다
- `Capybara.Hit`의 EditMode 테스트 — MonoBehaviour와 싱글톤이라 Play로 확인한다

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (이슈 1·2의 파일에 더한다)

기본 값: 누름 30, 시간 10, 배수 2. 「피버 중」은 `AddPress()`를 30번 부른 상태다. `DamageMultiplier`가 아직 없으므로 아래 시나리오는 모두 이미 동작하지 않는다.

### Fever.DamageMultiplier
- [ ] [정상] `Fever.DamageMultiplier` — 처음 상태에서 1이다
- [ ] [정상] `Fever.DamageMultiplier` — 피버 중(30번 누른 뒤)이면 2다
- [ ] [정상] `Fever.DamageMultiplier` — 피버 중에 `Tick(10f)`로 피버를 끝내면 1이다
- [ ] [정상] `Fever.DamageMultiplier` — 배수 3인 값으로 만든 피버 중이면 3이다
- [ ] [경계] `Fever.DamageMultiplier` — 29번 누른 상태면 1이다(가득 차기 직전)
- [ ] [경계] `Fever.DamageMultiplier` — 피버 중에 `Tick(9.9f)`를 부른 뒤에도 2다
- [ ] [경계] `Fever.DamageMultiplier` — 피버 중에 `AddPress()`를 부른 뒤에도 2다
- [ ] [경계] `Fever.DamageMultiplier` — 피버가 끝난 뒤 `AddPress()`를 한 번 부르면 1이다
- [ ] [경계] `Fever.DamageMultiplier` — 배수 1인 값(가장 작은 값)으로 만든 피버 중이면 1이다
- [ ] [예외] `Fever.DamageMultiplier` — 15번 누른 피버가 아닌 상태에서 `Tick(5f)`를 부른 뒤에도 1이다

## 완료 조건 대조

| 완료 조건(EditMode) | 시나리오 |
| --- | --- |
| 처음 상태의 `DamageMultiplier`는 1 | `Fever.DamageMultiplier` [정상] 처음 상태에서 1 |
| 29번 부른 `Fever`의 `DamageMultiplier`는 1 | `Fever.DamageMultiplier` [경계] 29번이면 1 |
| 30번 부른(피버 중) `Fever`의 `DamageMultiplier`는 2 | `Fever.DamageMultiplier` [정상] 피버 중이면 2 |
| `Tick(10f)`로 피버를 끝내면 `DamageMultiplier`는 1 | `Fever.DamageMultiplier` [정상] 끝내면 1 |
| 배수 3인 값으로 만든 피버 중이면 3 | `Fever.DamageMultiplier` [정상] 배수 3이면 3 |
| (완료 조건 없음, 시그니처의 실패하는 경우에서 나옴) | `Fever.DamageMultiplier` [예외] 피버가 아니면 1 |
| (완료 조건 없음, 경계 확인) | `Fever.DamageMultiplier` [경계] 9.9f 뒤 2 / 피버 중 `AddPress` 뒤 2 / 끝난 뒤 `AddPress` 뒤 1 / 배수 1 |

`FeverManager.Current`와 `Capybara.Hit`은 싱글톤·MonoBehaviour라 EditMode로 확인하지 않고 Play로 확인한다.

## Play로 확인

issues.md 이슈 3에서 옮겨 온 것이다. 구현 뒤 Play 모드에서 확인한다.

- [ ] Given 피버가 아닐 때, When 카피바라를 손으로 누르면, Then 클릭 파워만큼 골드가 오르고 플로터가 그 값을 보여 준다.
- [ ] Given 피버 중일 때, When 카피바라를 손으로 누르면, Then 클릭 파워의 두 배만큼 골드가 오르고 플로터도 두 배 값을 보여 준다.
- [ ] Given 피버 중일 때, When 오리가 자동 공격을 하면, Then 자동 파워의 두 배만큼 골드가 오르고 플로터도 두 배 값을 보여 준다.
- [ ] Given 게이지가 29번 찬 상태에서, When 30번째로 누르면, Then 그 클릭은 일반 대미지이고 그다음 누름부터 두 배다.
- [ ] Given 피버가 끝났을 때, When 카피바라를 누르면, Then 다시 일반 대미지로 돌아와 있다.
- [ ] Given 피버 중일 때, When 업그레이드로 클릭 파워를 올리면, Then 올린 값의 두 배가 들어간다.
