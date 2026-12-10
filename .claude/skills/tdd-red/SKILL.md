---
name: tdd-red
description: test-scenarios로 승인된 테스트 시나리오를 실패하는 테스트 코드로 바꿀 때 쓴다(TDD의 Red 단계). 사용법 "/tdd-red 1"(docs/features/{기능}/issue-{N}.md의 이슈 번호). 시그니처대로 빈 껍데기(stub)를 만들고 NUnit 테스트를 써서, 새 테스트가 「구현이 없어서」 실패하는지 확인한다.
argument-hint: <이슈 번호>
---

# 실패하는 테스트 만들기 (Red)

입력: 이슈 번호 `$ARGUMENTS`

`issue-{N}.md`의 승인된 시나리오를 NUnit EditMode 테스트로 바꾸고, 테스트가 컴파일되도록 시그니처대로 빈 껍데기(stub)를 만든다. 새 테스트는 모두 `NotImplementedException` 때문에 실패해야 하고, 기존 테스트는 모두 통과해야 한다.

```
0. 준비
1. 시그니처와 시나리오 읽기
2. stub 만들기
3. 시나리오를 테스트로 바꾸기
4. 컴파일, 서식 검사, EditMode 테스트 실행
5. 결과 알리기
```

## 지키는 것

- 만드는 것은 테스트 파일과 stub뿐이다. stub에 구현을 넣지 않는다.
- 씬, 프리팹, 에셋(`.asset`, `.prefab`, `.unity`)은 만들거나 고치지 않는다. `.meta`는 손으로 쓰지 않고 Unity가 만들게 둔다.
- 기존 코드(`Assets/01_Script` 아래 이미 있는 파일)는 고치지 않는다. 시그니처가 기존 파일을 고치라고 하면 멈추고 묻는다.
- 시그니처와 시나리오를 바꾸지 않는다. 그대로는 테스트를 쓸 수 없으면(이름이 모자라거나, 시그니처로 시나리오를 확인할 방법이 없으면) 멈추고 무엇이 왜 막히는지 알린다. `issue-{N}.md`도 고치지 않는다.
- 실패한 테스트를 통과시키려고 stub에 구현을 넣거나 테스트의 기대값을 바꾸지 않는다. 테스트를 고치는 것은 「구현이 없어서」가 아닌 이유(컴파일 오류, 잘못된 준비 코드, 잘못된 단언 방식)로 실패할 때뿐이다.
- 테스트를 돌리지 못했으면 돌리지 못했다고 알린다. 결과를 짐작해서 적지 않는다.
- 커밋은 사람이 요청할 때만 한다.

## 0. 준비

1. `$ARGUMENTS`에서 이슈 번호 N을 읽는다. 숫자가 없으면 멈추고 묻는다.
2. 기능 폴더를 찾는다. `docs/features/*/issue-{N}.md`가 하나뿐이면 그 폴더를 쓰고, 여럿이면 어느 기능인지 묻는다. `$ARGUMENTS`에 기능 이름이 있으면(예: `attendance 1`) 그것을 쓴다.
3. `issue-{N}.md`의 상태 줄을 본다. "시나리오 승인됨"이 아니면 멈추고, `/test-scenarios {N}`으로 시나리오 승인을 먼저 받아야 한다고 알린다.
4. 읽는다: `CLAUDE.md`, `.claude/rules/outgame.md`, 기존 테스트 `Assets/01_Script/Tests/Editor/Upgrade/UpgradeTests.cs`, `Assets/01_Script/Tests/Editor/Currency/CurrencyTests.cs`

## 1. 시그니처와 시나리오 읽기

`issue-{N}.md`에서 읽는다.

- 「시그니처」: 파일 경로, 타입, 멤버, Inspector 칸
- 「실패하는 경우」: 예외 타입
- 「테스트 시나리오」: 테스트 파일 경로와 시나리오 목록. 시나리오 개수를 세어 둔다(5단계에서 새 테스트 개수와 맞춘다).

시그니처의 파일이 이미 있으면 덮어쓰지 않는다. 멈추고, 이미 있는 파일과 시그니처가 같은지 다른지 알린다.

## 2. stub 만들기

시그니처의 파일마다 하나씩 만든다. 목적은 테스트가 컴파일되게 하는 것이다.

- 경로, 타입 이름, 상속, 구현하는 인터페이스, 특성(`[Serializable]`, `[CreateAssetMenu]`)은 시그니처 그대로 쓴다.
- 선언은 그대로 둔다: `const` 값, `[SerializeField] private` 필드와 필드 초기값(`= new List<T>()`), 이벤트 선언.
- 본문이 있는 멤버는 본문에 `throw new NotImplementedException();`만 둔다. 메서드, 생성자, 프로퍼티(`=> throw new NotImplementedException();`), Unity 메서드(`Awake`, `Start`, `OnDestroy`)가 모두 해당한다.
  - `protected override void Awake()`도 `base.Awake()`를 부르지 않고 예외만 던진다. stub은 씬에 붙지 않으므로 Play에 영향이 없다.
  - `bool`이나 값을 돌려주는 멤버도 기본값을 돌려주지 않고 예외를 던진다. 기본값을 돌려주면 몇몇 테스트가 우연히 통과한다.
- 필요한 `using`(`System`, `System.Collections.Generic`, `UnityEngine`, `UnityEngine.UI`, `TMPro`)을 넣는다.
- CLAUDE.md의 주석 규칙을 따른다: 클래스 위에 무엇을 하는 클래스인지 한 줄, 멤버 위에 시그니처의 한 줄 설명. 본문은 예외 한 줄뿐이라 단계 주석은 달지 않는다.
- 이름, 들여쓰기(공백 4칸), 중괄호(새 줄)는 CLAUDE.md의 코드 규칙을 따른다.

## 3. 시나리오를 테스트로 바꾸기

### 자리와 클래스

- 파일은 `issue-{N}.md`의 「테스트 파일」 경로에 만든다(`Assets/01_Script/Tests/Editor/{도메인}/`). 폴더가 없으면 만든다.
- 클래스 이름은 파일 이름과 같게 한다. 클래스 위에 한 줄 주석을 단다(예: `// 출석 보상 표가 줄 수, 종류, 수량 규칙을 지키는지 확인하는 테스트.`).
- 시나리오 하나에 `[Test]` 메서드 하나를 만든다. 시나리오를 합치거나 나누지 않는다.

### 메서드 이름

- 시나리오의 「조건이면 기대 동작이다」 부분을 띄어쓰기 대신 밑줄로 이은 한국어 이름으로 쓴다. 기존 테스트 `레벨_0이면_비용은_기본_비용이다`와 같은 모양이다.
- C# 이름에 쓸 수 없는 글자는 빼거나 말로 바꾼다.
  - 백틱, 따옴표, 괄호, 점, 쉼표는 뺀다: `` `double.Epsilon` `` → `doubleEpsilon`, `1,000,000` → `1000000`
  - 음수 부호는 말로 바꾼다: `-1` → `음수_1`
  - 기호로 된 값은 이름으로 쓴다: `InvalidOperationException을_던진다`
- 같은 파일에서 이름이 겹치면 앞에 대상 멤버를 붙인다(예: `GetReward_0일차를_물으면_ArgumentOutOfRangeException을_던진다`).

### 본문

- `// 준비:`, `// 실행:`, `// 확인:` 주석을 달고, 각각 무엇을 하는지 한 줄로 적는다. 기존 `UpgradeTests`와 같은 모양이다.
- 확인은 시나리오의 기대 동작 하나만 한다.
- 단언은 NUnit 제약 모델을 쓴다: `Assert.That(값, Is.EqualTo(...))`, `Assert.That(() => ..., Throws.TypeOf<T>())`, `Assert.That(() => ..., Throws.Nothing)`.
  - 예외 종류는 정확히 확인한다(`Throws.TypeOf<T>()`). `Throws.Exception`이나 `Throws.InstanceOf<Exception>()`은 `NotImplementedException`에도 통과하므로 쓰지 않는다.
  - 메시지에 들어갈 글자를 확인하는 시나리오는 `Throws.TypeOf<T>().With.Message.Contains("3일차")`로 쓴다.
- private 필드를 채울 때는 기존 테스트처럼 직렬화 글자(JSON)를 쓴다.
  - `[Serializable]` 클래스: `JsonUtility.FromJson<T>(json)`
  - ScriptableObject: `ScriptableObject.CreateInstance<T>()` 뒤 `JsonUtility.FromJsonOverwrite(json, so)`. 만든 인스턴스는 `[TearDown]`에서 `Object.DestroyImmediate`로 지운다.
  - 숫자는 `CultureInfo.InvariantCulture`로 글자로 바꾼다. NaN과 무한대는 JSON 숫자로 쓸 수 없으므로, 필요하면 Unity `JsonUtility`가 읽는 형식인지 먼저 확인하고, 읽지 못하면 멈추고 알린다.
  - enum은 정수로 쓴다(`(int)CurrencyType.Gem`). 정의되지 않은 값(예: 99)도 정수로 넣는다.
- 서버에서 받는 표(`.claude/rules/outgame.md`의 「서버 표 받아오기」)는 JSON을 흉내 내지 않는다.
  - 도메인 표와 줄은 생성자로 직접 만든다(`new AttendanceRewardTable(rewards)`). 잘못된 값은 만드는 순간 예외가 나므로 예외 시나리오는 `Assert.That(() => 만들기, Throws.TypeOf<T>())`로 쓴다. 값이 틀어진 표를 먼저 만들어 두고 나중에 검사하지 않는다.
  - NaN, 무한대, `double.Epsilon`, `double.MaxValue`는 `double` 값으로 바로 넣는다.
  - 글자를 값으로 바꾸는 `public static` 변환 메서드는 JSON 글자나 DTO 객체를 직접 넣어 확인한다. stub도 `throw new NotImplementedException()` 한 줄로 만든다.
  - `TableRequest`와 `UnityWebRequest`를 부르는 코드는 테스트도 stub도 만들지 않는다. 매니저가 인터페이스(`I...Source`)를 쓰는 동작이 필요하면 테스트 파일 안에 가짜 구현을 둔다.
- 기획 값이 여러 테스트에 쓰이면 `private const`나 `private static` 도우미 메서드로 모은다. 도우미 메서드 안에도 단계 주석을 단다. 호출 깊이는 1~2단계까지만 한다.
- 날짜는 고정된 기준일 하나(`private static readonly DateTime D = new DateTime(...)`)를 두고 `D.AddDays(1)`처럼 쓴다. `DateTime.Today`를 쓰지 않는다.
- 저장소 테스트처럼 PlayerPrefs를 쓰면 테스트용 키만 쓰고 `[TearDown]`에서 그 키를 지운다.

## 4. 컴파일, 서식 검사, EditMode 테스트 실행

1. 서식 검사: 프로젝트 루트에서 새 파일만 검사한다.

   ```
   dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn --include <새 파일 경로들>
   ```

   위반이 있으면 내가 만든 파일만 고친다.

2. 컴파일: `unity recompile`을 돌리고 출력에서 error 줄을 본다. Editor가 도메인 리로드 중이면 연결이 잠깐 끊기므로 몇 초 뒤 다시 시도한다(최대 6번).
   - 컴파일 오류가 있으면 stub이나 테스트를 고친다. 시그니처와 다르게 고쳐야만 컴파일된다면 멈추고 알린다.
3. EditMode 테스트: `unity command test run --mode editor --async-tests true --result-only`로 시작하고, `Temp/pipeline_test_status.json`이 실행 뒤에 바뀌고 `"status": "completed"`가 될 때까지 기다린다(최대 300초). 결과에서 테스트마다 `fullName`, `status`, `message`를 읽는다.
   - `unity` 명령이 없거나 Editor에 연결되지 않으면 멈추고 "테스트 미실행"으로 알린다. Unity Editor를 열어 달라고 한다.
4. 결과를 나눠 본다.

| 경우 | 판단 | 할 일 |
| --- | --- | --- |
| 새 테스트가 `NotImplementedException`으로 실패 | 맞다 | 그대로 둔다 |
| 새 테스트가 `Throws.TypeOf<T>()`에서 "But was: NotImplementedException"으로 실패 | 맞다(구현이 없어서 다른 예외가 남) | 그대로 둔다 |
| 새 테스트가 다른 이유로 실패(`NullReferenceException`, JSON을 못 읽음, 준비 코드 오류) | 틀리다 | 테스트를 고치고 다시 돌린다 |
| 새 테스트가 처음부터 통과 | 확인 필요 | 고치지 않고, 왜 통과하는지(예: `const` 값만 읽는 테스트) 알린다 |
| 기존 테스트가 실패 | 틀리다 | 내가 만든 파일 때문인지 본다. 내 파일 때문이면 고치고, 아니면 고치지 않고 알린다 |

5. 테스트를 고쳤으면 2~4를 다시 한다.

참고: 이 프로젝트의 Stop 훅(`.claude/hooks/domain-tests.sh`)은 `4.Domain`에 커밋하지 않은 변경이 있으면 응답을 마칠 때 EditMode 테스트를 돌리고, 실패가 있으면 결과를 알리라고 막는다. Red 단계에서는 새 테스트가 실패하는 것이 정상이다. 훅이 알린 실패가 4단계에서 확인한 「구현이 없어서」 실패와 같으면 그렇다고 알리고, 테스트나 stub을 고치지 않는다.

## 5. 결과 알리기

첫 줄에 이 형식으로 알린다.

```
새 테스트 N개 중 N개 실패, 기존 테스트 N개 통과
```

- 새 테스트 개수가 시나리오 개수와 같은지 적는다. 다르면 무엇이 빠졌거나 더해졌는지 적는다.
- 실패 이유가 모두 「구현이 없어서」인지 적는다. 처음부터 통과한 테스트가 있으면 이름과 이유를 적는다.
- 기존 테스트 중 실패한 것이 있으면 이름과 메시지를 적는다.
- 만든 파일: stub 파일, 테스트 파일 경로
- 고친 테스트가 있으면 무엇을 왜 고쳤는지
- 서식 검사와 컴파일 결과
- 커밋 여부(하지 않았으면 하지 않았다고)
- 다음 단계는 stub을 구현해 테스트를 통과시키는 것(Green)이라고 알린다.
