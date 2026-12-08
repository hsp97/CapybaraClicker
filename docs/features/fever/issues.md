# 피버 모드 이슈

- 기준 문서: [prd.md](prd.md)
- 이슈 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 있도록 나눴다. 위 이슈의 결과를 아래 이슈가 쓴다.
- 완료 조건은 Given-When-Then으로 적는다. EditMode 테스트로 확인할 수 없는 것은 「Play로 확인」에 따로 적는다.

| 순서 | 이슈 | 화면에서 보이는 동작 | 먼저 정할 것 |
| --- | --- | --- | --- |
| 1 | 손으로 누르면 피버 게이지가 찬다 | HUD에 게이지가 보이고, 카피바라를 누를 때마다 `Fill`과 `Percent`가 늘어난다 | `Capybara.Hit` 수정 승인(ADR-4) |
| 2 | 가득 차면 피버가 시작하고 10초 뒤 끝난다 | 30번째 누름에 `Banner`가 켜지고 `FEVER`가 보이며, 10초 뒤 게이지가 0으로 돌아간다 | 없음 |
| 3 | 피버 중 대미지가 두 배가 된다 | 피버 동안 손 클릭과 오리의 골드와 플로터 숫자가 두 배로 오른다 | 없음 |

---

## 이슈 1. 손으로 누르면 피버 게이지가 찬다

### 설명

피버 값 에셋과 게이지 상태를 만들고, 손 클릭으로 카피바라를 맞출 때마다 게이지를 채워 HUD의 `UI_FeverGauge`에 보여 준다. 이 이슈에서는 게이지가 가득 차기 전까지(1~29번)만 다룬다. 가득 찬 뒤의 피버 시작은 이슈 2에서 더한다.

작업 범위

- `4.Domain`: `FeverSpec`(생성자 포함), `FeverSpecSO`, `IReadOnlyFever`, `Fever`(`GaugeRatio`, `AddPress()`, 생성자 검사)
- `Assets/07_Data/FeverSpec.asset`: 누름 30, 시간 10, 배수 2
- `3.Manager`: `FeverManager`(`FeverSpecSO` 연결, `Awake`에서 `Fever` 생성, `AddPress()`, `event Action OnFeverChanged`)를 GameScene `--- Manager ---` 아래에 둔다. 값이 없으면 `Awake`에서 예외로 알린다.
- `Ingame/Capybara/Capybara.cs`: `Hit`에서 `clickType`이 `Manual`이면 `FeverManager.Instance.AddPress()`를 부른다(기존 코드라서 수정 전에 승인을 받는다).
- `UI/Fever`: `UI_FeverGauge`(`Start`에서 구독과 첫 그리기, `Fill`·`Percent`, `Banner` 끄기, `OnDestroy`에서 해제)
- 프리팹과 씬: `UI_FeverGauge` 프리팹을 HUD 프리팹의 `TopBar` 바로 아래 가운데에 놓고 스크립트 칸을 연결한다(Unity Editor에서).
- 테스트: `Tests/Editor/Fever/FeverTests.cs`

관련 결정: ADR-1, ADR-3, ADR-4, ADR-5, ADR-6, ADR-7

### 완료 조건

EditMode 테스트

- Given 누름 30·시간 10·배수 2인 값으로 만든 `Fever`가 있을 때, When 처음 상태를 보면, Then `GaugeRatio`는 0이다.
- Given 처음 상태의 `Fever`가 있을 때, When `AddPress()`를 한 번 부르면, Then true를 돌려주고 `GaugeRatio`는 1/30이다.
- Given 처음 상태의 `Fever`가 있을 때, When `AddPress()`를 15번 부르면, Then `GaugeRatio`는 0.5다.
- Given 처음 상태의 `Fever`가 있을 때, When `AddPress()`를 29번 부르면, Then `GaugeRatio`는 29/30이다.
- Given 누름 횟수가 1보다 작거나, 시간이 0 이하이거나, 배수가 1보다 작은 값이 있을 때, When `Fever`를 만들면, Then `ArgumentException` 계열 예외가 난다.

Play로 확인

- Given GameScene을 재생한 상태에서, When 화면을 보면, Then HUD의 `TopBar` 아래 가운데에 `UI_FeverGauge`가 보이고, `Fill`은 비어 있고 `Percent`는 `0%`이며 `Banner`는 꺼져 있다(프리팹의 샘플 값이 덮어써진다).
- Given 게이지가 0일 때, When 카피바라를 손으로 한 번 누르면, Then `Percent`가 `3%`로, `Fill`이 1/30만큼 늘어난다.
- Given 게이지가 0일 때, When 카피바라를 손으로 15번 누르면, Then `Percent`가 `50%`다.
- Given 게이지가 차 있을 때, When 오리가 자동 공격을 하면, Then 게이지가 늘지 않는다.
- Given 게이지가 차 있을 때, When 카피바라가 아닌 빈 곳을 누르면, Then 게이지가 늘지 않는다.
- Given 게이지가 차 있을 때, When 누르지 않고 기다리면, Then 게이지가 줄지 않는다.
- Given `FeverManager`에 `FeverSpec.asset`이 연결되지 않았을 때, When GameScene을 재생하면, Then Console에 무엇이 비었는지 적은 예외가 난다.
- Given 1080×2400 세로 화면에서, When 게이지를 보면, Then `TopBar`와 겹치지 않고 글자가 칸 안에 들어간다.

---

## 이슈 2. 가득 차면 피버가 시작하고 10초 뒤 끝난다

### 설명

게이지가 가득 차면 피버를 시작하고, 10초 뒤 끝나면 게이지를 0으로 비운다. 피버 중에는 게이지가 가득 찬 채로 있고 누른 횟수가 모이지 않는다. 화면에서는 `Banner`, `FEVER`, 피버용 `Fill` 스프라이트가 보인다. 대미지는 아직 그대로다(이슈 3).

작업 범위

- `4.Domain`: `Fever`에 `IsFever`, `Tick(deltaTime)`을 더하고 `AddPress()`가 가득 차면 피버를 시작하게 한다. `IReadOnlyFever`에 `IsFever`를 더한다.
- `3.Manager`: `FeverManager.Update`에서 `Time.deltaTime`을 `Tick`에 넘기고, 피버가 끝나면 이벤트를 낸다. 피버가 시작할 때도 `AddPress()` 결과로 이벤트가 난다.
- `UI/Fever`: `UI_FeverGauge`가 피버 중에는 `Fill`을 가득 채우고 `FeverGaugeFill_Fever` 스프라이트로 바꾸며(`Assets/03_Sprite/UI/Main`에 있음), `Percent`를 `FEVER`로, `Banner`를 켠다. 끝나면 원래 스프라이트와 `0%`로 돌린다. 스프라이트 칸은 Editor에서 연결한다.
- 테스트: `Tests/Editor/Fever/FeverTests.cs`에 더한다.

관련 결정: ADR-1, ADR-2, ADR-7

### 완료 조건

EditMode 테스트

- Given 처음 상태의 `Fever`가 있을 때, When `AddPress()`를 30번 부르면, Then 30번째에 true를 돌려주고 `IsFever`가 true이며 `GaugeRatio`는 1이다.
- Given `AddPress()`를 29번 부른 `Fever`가 있을 때, When 보면, Then `IsFever`는 false다.
- Given 피버 중인 `Fever`가 있을 때, When `AddPress()`를 부르면, Then false를 돌려주고 `GaugeRatio`는 1로 그대로이며 피버가 끝난 뒤 30번을 더 눌러야 다시 피버가 된다.
- Given 피버 중인 `Fever`가 있을 때, When `Tick(9.9f)`를 부르면, Then false를 돌려주고 `IsFever`는 true다.
- Given 피버 중인 `Fever`가 있을 때, When `Tick(10f)`를 부르면, Then true를 돌려주고 `IsFever`는 false이며 `GaugeRatio`는 0이다.
- Given 피버 중인 `Fever`가 있을 때, When `Tick(4f)`를 두 번 부른 뒤 `Tick(2f)`를 부르면, Then 마지막에 true를 돌려주고 피버가 끝난다.
- Given 피버가 아닌 `Fever`가 있을 때, When `Tick(5f)`를 부르면, Then false를 돌려주고 `GaugeRatio`는 그대로다.
- Given 피버가 끝난 `Fever`가 있을 때, When `AddPress()`를 부르면, Then `GaugeRatio`가 1/30부터 다시 찬다.

Play로 확인

- Given 게이지가 29번 찬 상태에서, When 카피바라를 한 번 더 누르면, Then `Banner`가 켜지고 `Percent`가 `FEVER`로 바뀌며 `Fill`이 가득 차고 피버용 스프라이트로 바뀐다.
- Given 피버 중일 때, When 카피바라를 계속 누르면, Then 표시가 그대로이고 10초 뒤 피버가 끝난다.
- Given 피버가 끝났을 때, When 화면을 보면, Then `Banner`가 꺼지고 `Percent`가 `0%`이며 `Fill`이 비고 원래 스프라이트로 돌아와 있다.
- Given 피버가 끝난 뒤, When 카피바라를 30번 더 누르면, Then 다시 피버가 시작한다.
- Given 피버 중일 때, When 아무것도 누르지 않고 10초를 기다리면, Then 피버가 스스로 끝난다.

---

## 이슈 3. 피버 중 대미지가 두 배가 된다

### 설명

피버 중에는 손 클릭과 오리의 대미지가 두 배가 되어 골드와 대미지 플로터에 반영된다. 게이지를 가득 채우는 클릭은 일반 대미지이고, 두 배는 다음 때리기부터다.

작업 범위

- `4.Domain`: `Fever`와 `IReadOnlyFever`에 `DamageMultiplier`(피버 중 기획 값 배수, 아니면 1)를 더한다.
- `3.Manager`: `FeverManager`가 `DamageMultiplier`를 읽게 내보낸다.
- `Ingame/Capybara/Capybara.cs`: `Hit`이 받은 `damage`에 배수를 곱한 뒤 골드를 더하고 `AddPress()`를 부르며 곱한 값으로 `ClickInfo`를 만든다(순서는 ADR-4. 기존 코드라서 이슈 1에서 받은 승인 범위에 이 수정도 들어가는지 확인한다).
- 테스트: `Tests/Editor/Fever/FeverTests.cs`에 더한다.

관련 결정: ADR-1, ADR-4

### 완료 조건

EditMode 테스트

- Given 처음 상태의 `Fever`가 있을 때, When `DamageMultiplier`를 보면, Then 1이다.
- Given `AddPress()`를 29번 부른 `Fever`가 있을 때, When `DamageMultiplier`를 보면, Then 1이다.
- Given `AddPress()`를 30번 부른(피버 중인) `Fever`가 있을 때, When `DamageMultiplier`를 보면, Then 2다.
- Given 피버 중인 `Fever`가 있을 때, When `Tick(10f)`로 피버를 끝내면, Then `DamageMultiplier`는 1이다.
- Given 배수 3인 값으로 만든 피버 중인 `Fever`가 있을 때, When `DamageMultiplier`를 보면, Then 3이다.

Play로 확인

- Given 피버가 아닐 때, When 카피바라를 손으로 누르면, Then 클릭 파워만큼 골드가 오르고 플로터가 그 값을 보여 준다.
- Given 피버 중일 때, When 카피바라를 손으로 누르면, Then 클릭 파워의 두 배만큼 골드가 오르고 플로터도 두 배 값을 보여 준다.
- Given 피버 중일 때, When 오리가 자동 공격을 하면, Then 자동 파워의 두 배만큼 골드가 오르고 플로터도 두 배 값을 보여 준다.
- Given 게이지가 29번 찬 상태에서, When 30번째로 누르면, Then 그 클릭은 일반 대미지이고 그다음 누름부터 두 배다.
- Given 피버가 끝났을 때, When 카피바라를 누르면, Then 다시 일반 대미지로 돌아와 있다.
- Given 피버 중일 때, When 업그레이드로 클릭 파워를 올리면, Then 올린 값의 두 배가 들어간다.
