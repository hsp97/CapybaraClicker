# 피버 모드 PRD

> 정의서(spec-fixed.md)와 다르면 이 문서를 따른다.

| 항목 | 정의서 | 이 문서 |
| --- | --- | --- |
| 기획 값 에셋 | 이름과 모양은 PRD에서 정한다 | `Assets/07_Data/FeverSpec.asset` 하나(`FeverSpecSO`, 줄이 하나인 값 에셋)다(ADR-3) |
| 게이지를 채우는 자리 | 손 클릭이 카피바라를 맞출 때 채운다 | `Capybara.Hit`이 클릭 종류가 `Manual`일 때 `FeverManager`를 불러 채운다. `Clicker`는 고치지 않는다(ADR-4) |
| 게이지를 가득 채운 그 클릭 | 정하지 않음 | 그 클릭은 일반 대미지다. 두 배는 다음 때리기부터다(ADR-4) |
| 시간 세기 | `Time.deltaTime`으로 센다 | `FeverManager.Update`가 `Time.deltaTime`을 엔티티에 넘긴다(ADR-2) |
| 이벤트 모양 | `OnXxxChanged` 이벤트로 알린다 | 인자 없는 `event Action OnFeverChanged`다. `outgame.md`의 `Action<T>` 예와 다르다(ADR-1) |

- 기준 문서: [spec-fixed.md](spec-fixed.md)
- 원문: [spec-original.md](spec-original.md)

## 1. 개요

### 목적

카피바라를 계속 누를 이유와 손맛을 더한다. 손으로 누르면 게이지가 차고, 가득 차면 잠깐 대미지가 두 배가 된다.

### 범위

포함하는 것은 아래와 같고, 넣지 않는 것은 4장에 모은다.

- 피버 게이지(손 클릭마다 참), 피버 모드(10초), 피버 중 대미지 두 배(손 클릭과 오리 모두)
- HUD의 `UI_FeverGauge`(`Fill`, `Percent`, `Banner`)가 게이지와 피버 상태를 보여 줌
- 피버 값(누름 횟수, 시간, 배수)을 두는 기획 값 에셋

### 값

| 항목 | 값 |
| --- | --- |
| 가득 차는 데 필요한 누름 | 30번 |
| 피버 시간 | 10초 |
| 피버 대미지 배수 | 2배 |

값은 `Assets/07_Data`의 기획 값 에셋에서 읽는다.

### 핵심 규칙

- 게이지는 손 클릭(`ClickType.Manual`)으로 카피바라를 맞출 때만 찬다. 오리는 채우지 않고, 누르지 않아도 줄지 않는다.
- 가득 차면 피버가 시작하고 10초 뒤 끝난다. 끝나면 게이지는 0이다.
- 피버 중에는 게이지가 가득 찬 채이고, 피버 중에 누른 횟수는 모이지 않는다.
- 피버 중 손 클릭과 오리의 대미지가 모두 두 배다.
- 게이지와 피버 상태는 저장하지 않는다. 게임에 들어올 때마다 0에서 시작한다.

## 2. 사용자 스토리

| ID | 스토리 | 수용 기준 |
| --- | --- | --- |
| US-1 | 플레이어로서, 카피바라를 누를수록 피버가 다가오는 것을 보고 싶다. | 손으로 누를 때마다 `Fill`과 `Percent`가 1/30씩 늘어난다. 오리의 자동 공격에는 늘지 않는다. |
| US-2 | 플레이어로서, 게이지가 가득 차면 피버가 시작된 것을 알고 싶다. | 게이지가 가득 차면 `Banner`가 켜지고 `Percent`가 `FEVER`로 바뀌며 `Fill`이 피버용 스프라이트로 바뀐다. |
| US-3 | 플레이어로서, 피버 동안 더 많은 골드를 벌고 싶다. | 피버 중 손 클릭과 오리의 대미지가 두 배로 들어가고, 대미지 플로터도 두 배 값을 보여 준다. |
| US-4 | 플레이어로서, 피버가 끝나면 다시 모으고 싶다. | 10초 뒤 피버가 끝나면 `Banner`가 꺼지고 게이지가 0이 되며 `Fill`이 원래 스프라이트로 돌아가 다시 찬다. |
| US-5 | 플레이어로서, 피버 중에 계속 눌러도 게이지가 엉키지 않기를 원한다. | 피버 중에는 게이지가 가득 찬 채로 있고 누른 횟수가 모이지 않는다. |

## 3. 기술 결정

각 결정은 Context / Decision / Alternatives / Consequences로 적는다.

전체 구조는 업그레이드, 출석과 같은 모양(엔티티, 읽기 전용 인터페이스, 매니저)의 B안으로 정했고, 그 결정은 ADR-6에 적는다. 저장하지 않는 상태라서 저장소와 유스케이스는 만들지 않는다. ADR-1~5와 ADR-7은 이 선택에 따라 정해지는 세부 결정이다.

### ADR-1. 게이지와 피버 상태의 모델

**Context**

- 상태는 "모은 누름 횟수"와 "피버 남은 시간" 둘이면 게이지 비율, 피버 여부, 대미지 배수를 모두 계산할 수 있다.
- 규칙이 여럿이다: 30번에 가득 참, 피버 중에는 모이지 않음, 10초 뒤 끝나고 0으로 비움. 경계(29번째와 30번째, 피버 마지막 순간)를 EditMode 테스트로 확인해야 한다.

**Decision**

- `4.Domain`에 엔티티 `Fever`를 둔다. 상태는 `_pressCount`(모은 누름 횟수)와 `_remainingTime`(피버 남은 시간, 피버가 아니면 0) 두 개다.
- 바깥에는 `IReadOnlyFever`로만 내보낸다.

| 멤버 | 규칙 |
| --- | --- |
| `GaugeRatio` | 피버 중이면 1, 아니면 `_pressCount ÷ 가득 차는 누름 횟수`(0~1) |
| `IsFever` | `_remainingTime > 0`이면 true |
| `DamageMultiplier` | 피버 중이면 기획 값의 배수, 아니면 1 |
| `AddPress()` | 피버 중이면 아무것도 하지 않고 false. 아니면 횟수를 하나 올리고, 가득 차면 피버를 시작(`_remainingTime = 기획 값 시간`)한다. 바뀌었으면 true |
| `Tick(deltaTime)` | 피버가 아니면 false. 피버 중이면 남은 시간을 줄이고, 0 이하가 되면 피버를 끝내며(`_pressCount = 0`, `_remainingTime = 0`) true. 끝나지 않았으면 false |

- 생성자는 `FeverSpec`을 받고, 누름 횟수가 1보다 작거나 시간이 0 이하이거나 배수가 1보다 작으면 예외로 막는다. `Upgrade` 생성자와 같은 방식이다.
- 엔티티는 시계도 Unity도 읽지 않는다. 시간은 `Tick`의 인자로만 받는다.
- 이벤트는 인자 없는 `event Action OnFeverChanged`다. 게이지와 피버 상태는 한 덩어리라 "무엇이 바뀌었는지"를 담을 종류가 없기 때문이다. `outgame.md`는 `Action<T>`를 예로 들지만 `CLAUDE.md`의 예(`OnCurrencyChanged`)는 인자가 없다.

**Alternatives**

- 매니저 필드로 들고 매니저가 판정(A안): 규칙이 `MonoBehaviour` 안에 들어가 EditMode로 테스트하기 어려워 고르지 않았다.
- 판정 서비스 인터페이스 뒤로 숨김(C안): Account와 모양은 같지만 규칙이 `5.Repository` 성격 계층에 들어가 검수하기 낯설어 고르지 않았다.
- `OnFeverChanged`가 바뀐 부분을 인자로 전달(`Action<FeverChange>`): 구독자가 UI 하나뿐이고 전부 다시 그리면 되어서 고르지 않았다.

**Consequences**

- 좋은 점: 시간과 싱글톤 없이 순수 NUnit으로 "30번째 누름에 피버 시작", "피버 중 누름 무시", "10초 뒤 끝남과 게이지 0"을 확인할 수 있다.
- 좋은 점: 대미지 배수가 `DamageMultiplier` 하나로 정해져 호출부에 규칙이 들어가지 않는다.
- 단점: 엔티티가 바뀌는 객체라서 매니저 밖에서 `Fever`를 직접 들고 바꾸지 않도록 지켜야 한다.
- 단점: 인자 없는 이벤트라 구독자는 매번 `IReadOnlyFever`를 다시 읽는다(값이 작아 부담은 없다).

### ADR-2. 피버 시간을 세는 방법과 시계

**Context**

- 정의서는 시간을 `Time.deltaTime`으로 세고, 앱을 떠나 있거나 일시정지한 동안 흐른 시간은 반영하지 않는다고 정했다.
- 엔티티는 시계를 읽지 않는 것이 ADR-1의 결정이다. 누군가 매 프레임 시간을 넘겨야 한다.

**Decision**

- `FeverManager.Update`가 `Time.deltaTime`을 `Fever.Tick`에 넘긴다. `Tick`이 true를 돌려주면(피버가 끝남) 이벤트를 한 번 낸다.
- 피버가 아닌 동안에는 `Tick`이 아무것도 하지 않으므로 이벤트도 나가지 않는다. 남은 시간은 화면에 보이지 않으므로 매 프레임 이벤트를 내지 않는다.
- 날짜 공급 같은 시계 인터페이스(`IDateProvider`)는 만들지 않는다. 엔티티가 `deltaTime`을 인자로 받는 것만으로 테스트할 수 있다.

**Alternatives**

- 코루틴 타이머(`WaitForSeconds`): 시간이 끝나는 순간만 알면 되지만, 규칙이 엔티티 밖으로 나가고 EditMode로 확인하기 어려워 고르지 않았다.
- 시작 시각을 저장하고 `Time.time`과 비교: 앱 복귀 때 흐른 시간이 반영되어 정의서와 어긋나서 고르지 않았다.
- `Time.unscaledDeltaTime`: 게임에 시간 배율 변경이 없어서 얻는 것이 없다.

**Consequences**

- 좋은 점: 엔티티 테스트가 `Tick(0.5f)` 같은 값만으로 끝난다.
- 좋은 점: 일시정지(`Time.timeScale = 0`)나 앱 정지 동안 피버 시간이 흐르지 않는다.
- 단점: 프레임이 크게 튀면(예: 에디터 정지) 한 번에 많은 시간이 지나 피버가 한 번에 끝날 수 있다. 시간 상한을 두지 않는다.

### ADR-3. 피버 값을 두는 기획 값 에셋

**Context**

- 값은 누름 횟수 30, 시간 10초, 배수 2배 세 개이고 코드 상수가 아니라 `Assets/07_Data`에 둔다(정의서).
- 업그레이드와 출석 값은 표 모양의 에셋이지만 피버는 줄이 하나다.

**Decision**

- `4.Domain`에 `[Serializable]` 클래스 `FeverSpec`(`PressesToFull`, `DurationSeconds`, `DamageMultiplier`)과 ScriptableObject `FeverSpecSO`를 둔다. `FeverSpecSO`는 `FeverSpec` 하나를 `[SerializeField] private`으로 들고 `Spec` 프로퍼티로 읽게 한다.
- 에셋은 `Assets/07_Data/FeverSpec.asset`이다. `FeverManager`의 `[SerializeField]` 칸에 연결한다(Editor 연결은 Claude가 한다).
- 값 검사는 `Fever` 생성자가 한다(ADR-1). 에셋에는 검사 코드를 넣지 않는다.
- `FeverSpec`은 테스트가 값을 넣어 만들 수 있게 생성자를 둔다.

**Alternatives**

- 코드 상수(`const`): 기획 값은 Inspector에서 바꾼다는 `outgame.md`와 어긋나서 고르지 않았다.
- `FeverManager`의 `[SerializeField]` 숫자 세 개: 에셋이 필요 없지만 기획 값이 씬에 묻히고 `07_Data` 규칙과 어긋나서 고르지 않았다.
- 표 에셋(`List<FeverSpec>`)에 한 줄: 줄이 하나인데 목록과 "한 줄인지" 검사를 더해야 해서 고르지 않았다.

**Consequences**

- 좋은 점: 기획이 에셋에서 30, 10, 2를 바로 바꿀 수 있다.
- 좋은 점: 업그레이드(`UpgradeSpec`)와 같은 이름과 모양이라 익숙하다.
- 단점: 에셋과 연결을 Editor에서 해야 한다. 연결이 비면 `FeverManager.Awake`가 예외로 알린다.

### ADR-4. 손 클릭, 오리, 매니저의 협력과 대미지 두 배 적용 자리

**Context**

- 때리기 한 번은 `Clicker`나 `AutoClicker`가 `Capybara.Hit(damage, hitPosition, clickType)`을 부르고, `Hit`이 골드를 더한 뒤 `ClickInfo`를 만들어 피드백에 넘긴다.
- 대미지 플로터는 `ClickInfo.Damage`를 보여 준다. 두 배 값이 플로터에 보이려면 `ClickInfo`를 만들기 전에 배수가 곱해져야 한다.
- `outgame.md`는 "게임 데이터를 바꾸는 곳은 한 군데로 모은다"고 정한다(골드는 `Capybara.Hit`에서만 더한다).
- 정의서는 게이지를 가득 채운 그 클릭에 두 배를 적용할지 정하지 않았다.

**Decision**

`Capybara.Hit`의 순서는 아래와 같다.

1. 받은 `damage`에 `FeverManager.Instance.DamageMultiplier`를 곱한다(피버가 아니면 1).
2. 곱한 값으로 골드를 더한다.
3. `clickType`이 `ClickType.Manual`이면 `FeverManager.Instance.AddPress()`를 부른다.
4. 곱한 값으로 `ClickInfo`를 만들어 피드백에 넘긴다.

- 배수는 `AddPress` 앞에서 읽는다. 그래서 게이지를 가득 채우는 30번째 클릭은 일반 대미지이고, 두 배는 다음 때리기부터다. 피버가 끝나는 쪽은 `Update`의 `Tick`이 끝낸 뒤의 때리기부터 일반 대미지다.
- `Clicker`와 `AutoClicker`는 고치지 않는다. 둘 다 원래 대미지를 넘기고, 오리도 `Hit`을 거치므로 두 배가 함께 적용된다.
- `FeverManager`는 `AddPress()`와 `DamageMultiplier`(읽기)를 내보낸다. 매니저끼리 서로 부르지 않는다(`FeverManager`는 `CurrencyManager`를 모른다).

**Alternatives**

- `Clicker`에서 게이지를 채움: 손 클릭만 알지만 빈 곳을 누른 것과 맞춘 것을 `Clicker`에서 구분해야 하고, 게임 데이터를 바꾸는 곳이 둘로 갈라져서 고르지 않았다.
- 두 배를 `Clicker`와 `AutoClicker`가 각각 곱함: 곱하는 곳이 둘이 되어 한쪽을 빠뜨릴 수 있어서 고르지 않았다.
- 가득 채운 클릭부터 두 배: "채우고 나서 곱한다"는 순서가 되어 `Hit` 안에서 상태를 두 번 읽어야 하고, 정의서의 "가득 차는 순간 피버가 시작한다"에서 그 클릭은 이미 때린 것으로 보는 편이 자연스러워 고르지 않았다.
- 피드백(`IFeedback`)에서 게이지를 채움: 피드백은 연출만 하고 게임 데이터를 바꾸지 않는다는 `ingame.md`와 어긋난다.

**Consequences**

- 좋은 점: 게임 데이터(골드, 게이지)가 모두 `Capybara.Hit`에서만 바뀐다.
- 좋은 점: 플로터, 골드, 오리가 한 값(곱한 대미지)을 쓴다.
- 단점: `Capybara.Hit`은 사용자가 만든 기존 코드다. 이 줄들을 더하는 수정은 승인을 받은 뒤 하고, 이슈에서 이 파일을 고치는 것으로 적는다.
- 단점: `Hit`이 매니저 둘을 부르게 되어 `Capybara`가 `FeverManager`에 의존한다. 매니저가 없으면 예외가 나므로 GameScene에 반드시 있어야 한다.

### ADR-5. 저장하지 않는 상태의 시작과 초기화

**Context**

- 게이지와 피버 상태는 저장하지 않고, 게임에 들어올 때마다 0에서 시작한다(정의서).
- `FeverManager`는 GameScene의 오브젝트라서 씬에 들어올 때마다 새로 만들어진다.

**Decision**

- `FeverManager.Awake`에서 `base.Awake()`를 먼저 부르고, `Instance != this`면 건너뛴다. 아니면 에셋의 `FeverSpec`으로 새 `Fever`를 만든다(게이지 0, 피버 아님).
- 저장소, `Load`, 저장 호출은 만들지 않는다. 계정과 상관없이 같은 방식이다.
- 앱이 백그라운드로 갔다 와도 상태를 건드리지 않는다. `Update`가 멈춰 있는 동안 시간이 흐르지 않을 뿐이다(ADR-2).

**Alternatives**

- `PlayerPrefs`에 게이지만 저장: 정의서가 저장하지 않는다고 정해서 고르지 않았다.
- 씬이 바뀔 때 `DontDestroyOnLoad`로 유지: 게임에 다시 들어올 때 0에서 시작해야 해서 고르지 않았다.

**Consequences**

- 좋은 점: 저장소와 계정 키를 만들지 않아 파일이 줄고, 계정끼리 섞일 일이 없다.
- 단점: 앱을 끄거나 씬을 다시 열면 모은 게이지와 피버가 사라진다. 정의서가 받아들인 것이다.

### ADR-6. 파일, 폴더, 이름 구성

**Context**

- 우리는 업그레이드와 출석을 엔티티, 읽기 전용 인터페이스, 매니저 모양으로 만들어 봤다. 같은 모양이어야 받은 코드를 읽고 검수할 수 있다.
- 구조 후보는 A안(매니저가 판정), B안(엔티티와 읽기 전용 인터페이스, 업그레이드·출석과 같은 모양), C안(`IFeverService`로 위임) 세 가지였다.

**Decision**

B안을 고른다(사용자 결정). `outgame.md`의 폴더 규칙을 따르고, 저장하지 않는 상태라서 `2.UseCase`와 `5.Repository`는 만들지 않는다.

```
Assets/01_Script/
├─ Outgame/Fever/
│  ├─ 3.Manager/
│  │  └─ FeverManager.cs
│  └─ 4.Domain/
│     ├─ Fever.cs
│     ├─ IReadOnlyFever.cs
│     ├─ FeverSpec.cs
│     └─ FeverSpecSO.cs
├─ UI/Fever/
│  └─ UI_FeverGauge.cs
└─ Tests/Editor/Fever/
   └─ FeverTests.cs

Assets/07_Data/FeverSpec.asset
```

- `FeverManager`는 GameScene의 `--- Manager ---` 아래에 둔다.
- 기존 `Ingame/Capybara/Capybara.cs`는 `Hit`에 줄을 더하는 수정만 한다(ADR-4).
- `UI_FeverGauge` 프리팹은 HUD 안 `TopBar` 바로 아래 가운데에 둔다(ADR-7).

**Alternatives**

- A안(매니저가 판정): 파일은 적지만 규칙이 매니저 안에 있어 EditMode 테스트가 어렵고, 규칙을 `4.Domain`에 두는 구조와 어긋나서 고르지 않았다.
- C안(`IFeverService`): Account와 같은 모양이지만 Upgrade, Attendance와 달라지고 검수가 낯설어서 고르지 않았다.
- "나중에 서버로 바꾸기 쉬운가"는 기준으로 삼지 않았다. 저장하지 않는 상태라서 어느 안이든 관련이 없다.

**Consequences**

- 좋은 점: 업그레이드와 출석 코드를 읽은 사람이 같은 순서로 읽고 검수할 수 있다.
- 좋은 점: 규칙을 엔티티 테스트로 확인할 수 있다.
- 단점: 테스트를 빼고 스크립트가 6개로 A안보다 많다.

### ADR-7. 화면 구성(`UI_FeverGauge`)과 갱신 시점

**Context**

- 프리팹 `UI_FeverGauge`는 `Gauge`(`Fill`, `Frame`, `Percent`, `Icon`)와 꺼져 있는 `Banner`(`Label`)로 이루어져 있고 애니메이션이 없다. 아직 HUD 어디에도 놓여 있지 않다.
- UI는 `Update`에서 다시 그리지 않고, `Start`에서 구독하고 처음 한 번 그린 뒤 `OnDestroy`에서 해제한다(CLAUDE.md).

**Decision**

- `UI/Fever`에 `UI_FeverGauge` 스크립트 하나를 두고 프리팹 루트에 붙인다. `Fill`(Image), `Percent`(TMP), `Banner`(GameObject), 피버·평소 스프라이트를 `[SerializeField] private`으로 연결한다(Editor 연결은 Claude가 한다).
- `Start`에서 `FeverManager.Instance.OnFeverChanged`를 구독하고 `Refresh()`로 처음 한 번 그린다. 프리팹에 박힌 샘플 값을 이때 덮어쓴다.
- `Refresh()`는 `IReadOnlyFever`를 읽어 아래처럼 그린다.

| 대상 | 평소 | 피버 중 |
| --- | --- | --- |
| `Fill` | `fillAmount = GaugeRatio`, 스프라이트 `Main_FeverGaugeFill` | `fillAmount = 1`, 스프라이트 `FeverGaugeFill_Fever` |
| `Percent` | `GaugeRatio`를 정수 퍼센트로(`0%`~`100%`) | `FEVER` |
| `Banner` | 꺼짐 | 켜짐 |

- 퍼센트는 `Mathf.FloorToInt(GaugeRatio * 100)`으로 버림한다(100%는 피버 중에만 나온다).
- `OnDestroy`에서 매니저가 남아 있으면 구독을 해제한다.
- 프리팹을 HUD 프리팹의 `TopBar` 바로 아래 가운데에 넣는다(Editor 작업은 Claude가 한다). 이 일은 이슈에 별도 작업으로 적는다.
- 글꼴은 프리팹이 쓰는 TMP 글꼴을 그대로 둔다. 바꿔야 하면 `Assets/06_Font`의 에셋을 쓴다.

**Alternatives**

- `Update`에서 매 프레임 `Fill`을 부드럽게 보간: 정의서가 연출 없이 바로 켜고 끈다고 정해서 고르지 않았다.
- 퍼센트를 반올림: 99.6%가 `100%`로 보이는데 피버가 아니라서 혼란스러워 버림으로 정했다.

**Consequences**

- 좋은 점: 화면이 이벤트가 올 때만 다시 그려져 `Update` 비용이 없다.
- 좋은 점: 규칙은 모두 `Fever`에 있고 UI는 읽어서 그리기만 한다.
- 단점: 이벤트에 인자가 없어 매번 전부 다시 그린다(값이 작아 부담은 없다).
- 단점: `FeverGaugeFill_Fever` 스프라이트가 프리팹이나 에셋에 실제로 있는지 이슈에서 확인해야 한다.

## 4. Out of Scope

이번 피버 기능에 넣지 않는다. 구현하다가 있으면 좋겠다고 느껴져도 더하지 않는다.

| 항목 | 비고 |
| --- | --- |
| 오리 자동 공격으로 게이지 채우기, 누르지 않을 때 게이지 감소 | 정의서 범위 밖이다 |
| 게이지·피버 상태 저장(계정별, 서버) | 게임에 들어올 때마다 0에서 시작한다(ADR-5) |
| 피버 때 사운드, 카메라 흔들기, 배너 애니메이션 | 켜고 끄기만 한다(ADR-7) |
| `Fill` 부드러운 보간, 피버 남은 시간 표시 | 연출 없이 바로 바꾼다(ADR-7) |
| 앱 복귀 때 흐른 시간 반영, 프레임이 튈 때의 시간 상한 | `Time.deltaTime`으로만 센다(ADR-2) |
| 게이지를 가득 채운 그 클릭에 두 배 적용 | 다음 때리기부터 두 배다(ADR-4) |
| 피버 값 검사용 전용 Inspector | `Fever` 생성자가 검사한다(ADR-3) |
| `Clicker`, `AutoClicker` 수정 | 게이지와 두 배는 `Capybara.Hit`에서만 처리한다(ADR-4) |
| UI 위를 눌러도 카피바라가 맞는 기존 버그 | 피버와 별개로 처리한다 |
| `FeverManager`, `UI_FeverGauge`의 EditMode 테스트(싱글톤 대체) | 규칙은 `Fever` 테스트로, 화면은 Play로 확인한다(ADR-1, ADR-7) |
