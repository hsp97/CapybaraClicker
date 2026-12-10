---
name: test-scenarios
description: 이슈 하나를 구현하기 전에 시그니처를 먼저 정하고, 완료 조건으로 테스트 시나리오를 뽑을 때 쓴다. 사용법 "/test-scenarios 1"(docs/features/{기능}/issues.md의 이슈 번호). 다음 단계에서 이 시나리오를 실패하는 테스트로 바꾼다.
argument-hint: <이슈 번호>
---

# 테스트 시나리오 뽑기

입력: 이슈 번호 `$ARGUMENTS`

이슈 하나의 시그니처를 정하고, 그 시그니처로 테스트 시나리오를 뽑아 `docs/features/{기능}/issue-{N}.md`에 적는다. 구현 코드와 테스트 코드는 쓰지 않는다. 다음 단계에서 이 시나리오를 실패하는 테스트로 바꾼다.

```
0. 준비
1. 시그니처 정하기
2. 시그니처 승인        ← 멈춤 1
3. 시그니처 적기
4. 시나리오 뽑기
5. 시나리오 적기
6. 완료 조건과 대조
7. 시나리오 승인        ← 멈춤 2
```

## 지키는 것

- 구현 코드와 테스트 코드를 쓰지 않는다. `Assets/` 아래 파일을 만들거나 고치지 않는다. 이 단계에서 만들거나 고치는 파일은 `issue-{N}.md` 하나뿐이다.
- 멈춤 두 곳에서는 보여 주고 승인을 기다린다. 승인 전에는 다음 단계로 넘어가지 않는다. 수정 요청이 오면 고쳐서 다시 보여 주고 다시 승인을 받는다.
- 이름, 규칙, 구조를 내가 새로 정해야 하면 추천과 이유를 붙여 묻는다. PRD와 이슈에 정해진 것은 그대로 따른다.
- `issues.md`, `prd.md`, `spec-fixed.md`는 고치지 않는다. 시그니처를 정하다가 문서와 어긋나거나 문서가 틀린 곳을 찾으면, 어디가 왜 어긋나는지 알리고 묻는다.
- 이 프로젝트에 없는 것(GitHub Issues, PR, E2E 테스트, CI)은 쓰지 않는다. 테스트는 EditMode 테스트와 「Play로 확인」 두 가지뿐이다.
- 커밋은 사람이 요청할 때만 한다.

## 0. 준비

1. `$ARGUMENTS`에서 이슈 번호 N을 읽는다. 숫자가 없으면 멈추고 이슈 번호를 묻는다.
2. 기능 폴더를 찾는다.
   - `docs/features/*/issues.md`가 하나뿐이면 그 폴더를 쓴다.
   - 여럿이면 멈추고 어느 기능인지 묻는다. `$ARGUMENTS`에 기능 이름이 함께 있으면(예: `attendance 1`) 그것을 쓴다.
3. `issues.md`에 「이슈 N.」이 있는지 본다. 없으면 멈추고 알린다.
4. `docs/features/{기능}/issue-{N}.md`가 이미 있으면 읽고, 이어서 할지(승인된 부분은 그대로 둔다) 새로 쓸지 묻는다.
5. 읽는다.
   - `CLAUDE.md`, `.claude/rules/outgame.md`, `.claude/rules/ingame.md`
   - `issues.md`의 이슈 N 전체와, 이슈 N이 쓰는 앞 이슈들의 작업 범위
   - `prd.md`의 「정의서와 다른 곳」 표, 이슈 N의 「관련 결정」 ADR, 4장 Out of Scope
   - 지금 코드: 이슈 N이 고치거나 기대는 파일, 그리고 따를 패턴(아래 「따를 패턴」의 파일)
6. 이슈 N의 「먼저 정할 것」에 남은 TODO가 있는지 본다. `prd.md`에서 아직 TODO이면 멈추고, 그 TODO를 정해야 시그니처를 정할 수 있다고 알린다. 추천과 이유를 붙여도 되지만 정하는 것은 사람이다.

## 1. 시그니처 정하기

이슈 N의 「작업 범위」에 나온 타입마다 정한다.

### 정할 것

- 파일 자리: `Assets/01_Script/...` 전체 경로. `outgame.md`의 폴더 규칙(`Outgame/{도메인}/{번호}.{계층}/`, `UI/{도메인}/`, `Tests/Editor/{도메인}/`)을 따른다.
- 타입: `class`, `interface`, `enum`, `[Serializable] class`, `ScriptableObject`, `MonoBehaviour`(`SingletonBehaviour<T>` 상속 여부)와 구현하는 인터페이스
- 공개 멤버: 생성자, 메서드, 프로퍼티, 이벤트의 이름, 매개변수 타입과 이름, 반환 타입. 한 줄 설명을 붙인다.
- Inspector 칸: `[SerializeField] private` 필드의 이름과 타입(기획 값, 매니저의 테이블, UI가 연결할 오브젝트)
- 실패하는 경우: 메서드마다 어떤 때 무엇을 돌려주는지(`false`, 빈 값, 처음 상태), 어떤 예외를 어떤 조건에서 던지는지(예외 타입과 메시지에 들어갈 내용)
- 이 이슈에서 만들지 않는 멤버: PRD에는 있지만 뒤 이슈에서 더하는 멤버는 "이슈 M에서"라고 적고 지금 시그니처에 넣지 않는다. 화면에서 보이는 동작에 쓰이지 않는 멤버를 미리 만들지 않는다.

### 따를 패턴

새로 짓지 말고 이미 있는 모양을 따른다. 시그니처를 정하기 전에 아래 파일을 읽는다.

| 만들 것 | 따를 파일 | 따를 점 |
| --- | --- | --- |
| 엔티티 | `Outgame/Upgrade/4.Domain/Upgrade.cs` | 생성자에서 잘못된 값을 이름과 값을 적은 `ArgumentException` 계열로 막는다. 상태는 `{ get; private set; }`이고 `TryXxx()`가 `bool`을 돌려주며 바꾼다. 계산 값은 식 본문 프로퍼티다. |
| 읽기 전용 인터페이스 | `Outgame/Upgrade/4.Domain/IReadOnlyUpgrade.cs` | 엔티티의 읽기 멤버만 담는다. 매니저는 이 타입으로만 내보낸다. |
| 기획 값 한 줄 | `Outgame/Upgrade/4.Domain/UpgradeSpec.cs` | `[Serializable]`, `[SerializeField] private _camelCase` 필드와 같은 이름의 읽기 전용 프로퍼티 |
| 기획 값 테이블 | `Outgame/Upgrade/4.Domain/UpgradeSpecTableSO.cs` | `[CreateAssetMenu(fileName, menuName = "CapybaraClicker/...")]`, `List<T>` 필드, `IReadOnlyList<T>` 프로퍼티 |
| 서버 표 | `.claude/rules/outgame.md`의 「서버 표 받아오기」, `Outgame/Attendance/` | 도메인 표는 일반 클래스에 생성자 검사, DTO는 `5.Repository`의 문자열 필드, `I...Source`는 `Awaitable<표> Load()`, 변환은 `public static` 메서드 |
| 매니저 | `Outgame/Upgrade/3.Manager/UpgradeManager.cs` | `SingletonBehaviour<T>`, `protected override void Awake()`에서 `base.Awake()`와 `Instance != this` 검사, 저장소 인터페이스 필드, 바꾸면 저장 뒤 이벤트 |
| 유스케이스 | `Outgame/Upgrade/2.UseCase/PurchaseUpgradeUseCase.cs` | 일반 클래스, `CanExecute(...)`와 `Execute(...)`, `Execute`에서 `CanExecute`를 다시 확인 |
| 저장소 | `Outgame/Upgrade/5.Repository/IUpgradeRepository.cs`, `PlayerPrefsUpgradeRepository.cs` | 인터페이스는 `Save`/`Load`만, 불러온 값이 깨졌으면 기본값으로 바로잡기 |
| UI | `UI/Upgrade/UI_UpgradeItem.cs` | `UI_` 접두, `Start`에서 구독과 처음 그리기, `OnDestroy`에서 매니저가 남아 있으면 해제 |
| 테스트 | `Tests/Editor/Upgrade/UpgradeTests.cs` | 한국어 밑줄 메서드 이름, 준비·실행·확인 주석, private 필드 값은 `JsonUtility`로 채우기 |

- 이름은 CLAUDE.md의 코드 규칙(PascalCase, `_camelCase`, `I` 접두, 상수 PascalCase)과 「용어」 표를 따른다.
- PRD의 ADR이 정한 이름(클래스, 메서드, 키 형식)이 있으면 그대로 쓴다. 바꾸고 싶으면 이유를 붙여 묻는다.
- 매니저는 UI를 모르고, 매니저끼리 부르지 않는다. 시그니처가 이 규칙을 어기게 되면 멈추고 알린다.

## 2. 시그니처 승인 (멈춤 1)

정한 시그니처를 보여 준다.

- 파일별로 묶어 C# 선언만 코드 블록으로 보인다. 메서드 본문은 `{ }`나 `;`로 비워 둔다. 구현은 쓰지 않는다.
- 아래에 실패하는 경우 표(멤버 | 조건 | 결과)를 둔다.
- 내가 판단해서 정한 이름이나 규칙, PRD와 다른 점, 이 이슈에서 만들지 않고 미룬 멤버를 따로 적는다.

승인을 받을 때까지 기다린다.

## 3. 시그니처 적기

승인된 시그니처를 `docs/features/{기능}/issue-{N}.md` 위쪽에 적는다.

````
# 이슈 N. {issues.md의 제목}

- 기준: [issues.md](issues.md) 이슈 N, [prd.md](prd.md) {관련 ADR}
- 상태: 시그니처 승인됨 / 시나리오 승인 대기

## 시그니처

### `{파일 경로}`
```csharp
{선언}
```

### 실패하는 경우
| 멤버 | 조건 | 결과 |

### 이 이슈에서 만들지 않는 것
- {멤버} — 이슈 M에서
````

## 4. 시나리오 뽑기

승인된 시그니처의 공개 멤버마다, EditMode로 확인할 수 있는 동작을 시나리오로 뽑는다.

### 형식

```
- [ ] [정상] 대상 — 조건이면 기대 동작이다
- [ ] [경계] 대상 — 조건이면 기대 동작이다
- [ ] [예외] 대상 — 조건이면 기대 동작이다
```

- 대상: `타입.멤버` (예: `Attendance.TryClaim`)
- 조건: 시작 상태와 입력. 날짜는 기준일 D와 D+1, D-1처럼 적는다.
- 기대 동작: 돌려주는 값, 바뀐 상태, 던지는 예외 타입을 관찰 가능한 말로 적는다.
- 시나리오 하나는 테스트 하나가 된다. 한 시나리오에 확인을 여러 개 섞지 않는다.

### 나누는 법

| 분류 | 뽑는 것 |
| --- | --- |
| 정상 | 이슈가 화면에서 보여 주려는 동작의 기본 흐름 |
| 경계 | 처음 상태, 최솟값·최댓값(예: 0칸, 7칸), 바로 옆 값(D와 D+1), 같은 행동 두 번, 한 바퀴를 넘는 순간 |
| 예외 | 실패하는 경우 표의 행마다 하나 이상. `false`나 기본값을 돌려주는 실패와 예외를 던지는 실패를 모두 포함 |

- 실패하는 경우 표의 모든 행에 시나리오가 있어야 한다.
- 서버 표의 변환 메서드는 시나리오로 만든다: `count`와 `items` 개수가 다름, 글자를 값으로 바꾸지 못함(종류, 수량), 규칙 위반(줄 수, 수량 0 이하). `UnityWebRequest`로 서버에 연결하는 동작은 시나리오로 만들지 않고 「Play로 확인」에 옮긴다.
- MonoBehaviour, 싱글톤, 씬, PlayerPrefs에 기대야만 확인되는 동작은 시나리오로 만들지 않는다. 다만 이슈가 저장소 EditMode 테스트를 정했으면(테스트용 키만 쓰고 끝나면 지운다) 저장소 시나리오는 만든다.

## 5. 시나리오 적기

`issue-{N}.md` 아래쪽에 적는다.

```
## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/{도메인}/{대상}Tests.cs`

### {타입 이름}
- [ ] [정상] ...
- [ ] [경계] ...
- [ ] [예외] ...
```

## 6. 완료 조건과 대조

`issues.md` 이슈 N의 완료 조건을 시나리오와 한 줄씩 맞춘다.

- EditMode 완료 조건마다 그것을 확인하는 시나리오가 있는지 본다. 없으면 시나리오를 더한다.
- 시나리오는 있는데 완료 조건에 없는 것은 남겨 두되, 대조 표에 "완료 조건 없음(시그니처의 실패하는 경우에서 나옴)"처럼 출처를 적는다.
- 「Play로 확인」 완료 조건은 시나리오로 만들지 않는다. `issue-{N}.md`에 그대로 옮겨 적는다.

```
## 완료 조건 대조

| 완료 조건(EditMode) | 시나리오 |
| --- | --- |
| Given ... When ... Then ... | `Attendance.TryClaim` [정상] 처음 상태에서 D에 ... |

## Play로 확인

issues.md 이슈 N에서 옮겨 온 것이다. 구현 뒤 Play 모드에서 확인한다.

- [ ] Given ..., When ..., Then ...
```

## 7. 시나리오 승인 (멈춤 2)

보여 줄 것

- 분류별 시나리오 개수와 시나리오 목록
- 대조 결과: 완료 조건에 없어서 더한 시나리오, 완료 조건이 없는 시나리오
- 옮겨 적은 「Play로 확인」 항목 수

승인을 받을 때까지 기다린다. 승인되면 `issue-{N}.md`의 상태 줄을 "시나리오 승인됨"으로 바꾸고, 다음 단계는 이 시나리오를 실패하는 테스트로 바꾸는 것이라고 알린다.

## 보고할 것

- 만들거나 고친 파일(`issue-{N}.md` 하나여야 한다)
- 내가 판단해서 정한 것
- 문서와 어긋나서 묻고 있는 것
- 커밋 여부(하지 않았으면 하지 않았다고)
