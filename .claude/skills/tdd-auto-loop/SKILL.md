---
name: tdd-auto-loop
description: 이슈 하나(또는 범위)를 시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋 순서로 사람에게 묻지 않고 끝까지 돌릴 때 쓴다. 사용법 "/tdd-auto-loop 2" 또는 "/tdd-auto-loop 2-5". 각 단계는 서브에이전트가 따로 하고, 이 세션은 결과 JSON만 받는다. Play 확인은 하지 않고 사람이 볼 목록으로 남긴다.
argument-hint: <이슈 번호 | 시작-끝>
---

# TDD 자율 루프

입력: `$ARGUMENTS` (이슈 번호 하나, 또는 `2-5`처럼 범위. 앞에 기능 이름을 붙일 수 있다: `attendance 2-5`)

이슈를 받아 아래 순서로 진행하되, 사람에게 묻지 않고 끝까지 간다. 화면을 보는 Play 확인과 씬·프리팹 연결은 하지 않고, 끝날 때 사람이 볼 목록으로 남긴다.

```
0. 사전 점검          (이 세션)
1. 시나리오           (서브에이전트: test-scenarios)
2. Red                (서브에이전트: tdd-red)
3. Green              (서브에이전트: tdd-green, 최대 3번)
4. 완료 조건 검증      (서브에이전트: ac-verifier)
5. Refactor           (서브에이전트: tdd-refactor)
6. 커밋               (이 세션)
```

범위를 받으면 한 이슈씩 차례로 0~6을 돌린다. 한 이슈가 STOP이면 그 뒤 이슈는 시작하지 않고 끝낸다.

## 지키는 것

- 사람의 동의 없이 끝까지 간다. 중간에 사람에게 묻지 않는다. 모호하면 묻지 말고 STOP한다.
- 이 세션은 코드 본문(`Assets/**/*.cs`)을 직접 읽지 않는다. 코드를 읽고 쓰는 일은 서브에이전트만 한다. 이 세션이 읽는 것은 `docs/features/**`, `git status`, `git diff --stat`, 서브에이전트가 돌려준 JSON뿐이다.
- 씬, 프리팹, 에셋(`.unity`, `.prefab`, `.asset`)은 어떤 단계에서도 만들거나 고치지 않는다.
- 테스트 파일은 Red 단계에서만 쓴다. 다른 단계에서 테스트 파일을 고쳐야 하면 STOP이다.
- 이번 이슈 밖의 파일은 고치지 않는다. 커밋도 이번 이슈의 파일만 한다.
- 푸시는 하지 않는다. 사람이 결과를 본 뒤 한다.

## 서브에이전트 띄우는 법

- 각 단계는 Agent(Task) 도구로 새 서브에이전트를 띄워 실행한다. 단계끼리 맥락을 넘기지 않는다. 넘길 것은 아래 「단계별 요청」의 입력값뿐이다.
- 1·2·3·5단계는 `general-purpose` 에이전트에게 해당 스킬 파일(`.claude/skills/{스킬}/SKILL.md`)을 읽고 따르라고 요청한다.
- 4단계는 `ac-verifier` 에이전트로 한다. Green을 한 서브에이전트와 반드시 나눈다(같은 에이전트에게 SendMessage로 이어서 시키지 않는다).
- 서브에이전트는 전경으로 띄운다(`run_in_background: false`). 다음 단계가 앞 단계의 결과에 기댄다.
- 모든 요청 끝에 아래 「자율 모드」 문단을 그대로 붙인다.

### 자율 모드 (모든 서브에이전트 요청 끝에 붙인다)

```
[자율 모드]
- 하위 Skill에 있는 사람 승인(멈춤, 승인받기, 묻기)은 스스로 통과한다. 추천안이 있으면 추천안을 고른다.
- 사람에게 묻지 마라. 모호하거나, 문서끼리 어긋나거나, 이름·규칙을 새로 정해야 하는데 문서에 근거가 없으면 STOP으로 끝내라. 추측 금지.
- 씬, 프리팹, 에셋은 만들거나 고치지 마라. 커밋하지 마라.
- 출력은 아래에 정한 JSON 한 블록(```json ... ```)만 쓴다. 그 밖의 글은 쓰지 않는다. 키를 더하거나 빼거나 이름을 바꾸지 않는다.
```

## 다시 하기

- Green만 최대 3번 띄운다. `status`가 `"RETRY"`이면 앞 시도의 `remainingFailures`를 입력에 넣어 새 서브에이전트로 다시 띄운다. 3번째도 `"RETRY"`이면 STOP(「Green 3번 실패」).
- 다른 단계는 다시 하지 않는다. 다만 돌려준 글이 정한 JSON 모양이 아니면(JSON이 아님, 키가 빠지거나 더해짐, 값의 형식이 틀림) 같은 요청으로 1번 다시 띄운다. 또 틀리면 STOP(「JSON 모양 오류」).
- 서브에이전트가 `"STOP"`을 돌려주면 다시 하지 않고 바로 STOP한다.

## 진행 알리기

단계가 끝날 때마다 한 줄만 쓴다.

```
[이슈 2][사전 점검] OK
[이슈 2][시나리오] OK (14개, 이미 동작 1개)
[이슈 2][Red] OK (실패 13개: 구현 없음 11, 아직 안 함 2 / 이미 동작 통과 1)
[이슈 2][Green] RETRY (1번째, 남은 실패 2개)
[이슈 2][Green] OK (2번째, 실패 13개 → 0개)
[이슈 2][검증] OK (EditMode 4/4 충족, Play 6개)
[이슈 2][Refactor] OK (3개 중 3개 적용)
[이슈 2][커밋] OK (a1b2c3d)
[이슈 3][Red] STOP (그 밖의 실패 1개)
```

## 0. 사전 점검 (이 세션)

1. `$ARGUMENTS`에서 이슈 번호(또는 범위)와 기능 이름을 읽는다. 숫자가 없으면 STOP. 기능 이름이 없으면 `docs/features/*/issues.md`가 하나일 때만 그 폴더를 쓰고, 여럿이면 STOP.
2. `issues.md`에 「## 이슈 N.」이 있고, 그 아래에 완료 조건이 하나 이상 있는지 본다. 없으면 STOP.
3. 그 완료 조건을 「EditMode」와 「Play로 확인」으로 나눠 센다. EditMode 조건이 0개이면 이 이슈는 2·3단계(Red, Green)를 건너뛴다.
4. `git status --porcelain`이 비어 있는지 본다. 커밋하지 않은 변경이 하나라도 있으면 STOP(「커밋하지 않은 변경 있음」, 파일 목록을 적는다). 범위의 두 번째 이슈부터는 앞 이슈의 커밋 뒤에 다시 본다.
5. EditMode 테스트를 돌릴 수 있는지 본다: `unity status`로 이 프로젝트의 Editor가 연결되어 있는지 확인한다. 연결되어 있지 않으면 STOP(「Unity Editor 미연결」).

## 단계별 요청, JSON, STOP

각 단계의 JSON은 아래 모양 그대로 쓴다. 값은 예시다. `status`는 `"OK"`, `"STOP"`(Green만 `"RETRY"`도 있음) 중 하나이고, `"STOP"`일 때 `reason`에 이유를 한 문장으로 적는다. `"OK"`이면 `reason`은 `null`이다.

### 1. 시나리오 (test-scenarios)

요청에 넣을 것: 기능 이름, 이슈 번호, `.claude/skills/test-scenarios/SKILL.md`를 따르라는 것, 그리고 아래 추가 규칙.

- 멈춤 1(시그니처 승인)과 멈춤 2(시나리오 승인)는 스스로 통과하고, `issue-{N}.md`의 상태 줄을 "시그니처 승인됨 / 시나리오 승인됨 (자율 루프)"로 적는다.
- `issue-{N}.md`가 이미 있으면 승인된 부분은 그대로 두고 이어서 쓴다.
- 앞 이슈에서 이미 만든 코드 때문에 지금도 통과할 시나리오는 분류 뒤에 `[이미 동작]`을 붙인다: `- [ ] [경계] [이미 동작] ...`. 붙일지는 지금 코드를 읽고 판단한다.

```json
{
  "stage": "scenarios",
  "status": "OK",
  "issue": 2,
  "feature": "attendance",
  "scenarioCount": 14,
  "alreadyWorking": ["Attendance.TodayDay — 처음 상태면 1이다"],
  "editModeConditions": 4,
  "playChecks": ["Given 처음 상태에서, When ClaimButton을 누르면, Then 젬 10이 오른다."],
  "files": ["docs/features/attendance/issue-2.md"],
  "reason": null
}
```

STOP 조건:
- EditMode 완료 조건이 있는데 시나리오가 5개보다 적다
- EditMode 완료 조건 중 시나리오와 짝지어지지 않은 것이 있다
- 이슈의 「먼저 정할 것」에 TODO가 남아 있다
- 시그니처를 정하다 `issues.md`·`prd.md`와 어긋나는 곳을 찾았다
- 이름이나 규칙을 새로 정해야 하는데 문서와 기존 패턴에 근거가 없다
- `files`에 `issue-{N}.md` 말고 다른 파일이 있다

### 2. Red (tdd-red)

EditMode 완료 조건이 0개이면 건너뛴다. 진행 줄은 `[Red] SKIP (EditMode 조건 없음)`으로 쓴다.

요청에 넣을 것: 기능 이름, 이슈 번호, `.claude/skills/tdd-red/SKILL.md`를 따르라는 것, 1단계의 `alreadyWorking` 목록, 그리고 아래 추가 규칙.

- 시그니처의 파일이 이미 있으면(앞 이슈에서 만든 파일에 멤버를 더하는 경우) 덮어쓰지 말고, 더할 멤버만 stub으로 더한다.
- 새 테스트의 실패를 세 가지로 나눠 센다.
  - `noImplementation`: `NotImplementedException` 때문에 실패(또는 `Throws.TypeOf<T>()`에서 "But was: NotImplementedException")
  - `notYetBehavior`: 있는 코드가 아직 그 일을 하지 않아서 실패(기대값과 다른 값, 예외가 나지 않음)
  - `other`: 컴파일 오류, 테스트 준비 코드의 예외, 잘못된 Assert, `NullReferenceException` 같은 그 밖의 이유
- `other`가 생기면 tdd-red의 규칙대로 테스트를 고쳐 다시 돌린다. 마지막 실행 결과로 센다.

```json
{
  "stage": "red",
  "status": "OK",
  "issue": 2,
  "newTests": 14,
  "failed": { "noImplementation": 11, "notYetBehavior": 2, "other": 0 },
  "otherFailures": [],
  "passedFromStart": ["Validate_..._이미_동작하는_테스트_이름"],
  "passedNotMarked": [],
  "existingTests": { "total": 49, "passed": 49 },
  "files": [
    "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs",
    "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs"
  ],
  "reason": null
}
```

STOP 조건:
- `failed.other`가 1개 이상이다(`otherFailures`에 테스트 이름과 메시지)
- `passedNotMarked`가 비어 있지 않다(「이미 동작」으로 표시하지 않았는데 처음부터 통과)
- `newTests`가 1단계의 `scenarioCount`와 다르다
- 기존 테스트가 하나라도 실패한다
- 테스트를 돌리지 못했다

### 3. Green (tdd-green, 최대 3번)

EditMode 완료 조건이 0개이면 건너뛴다. 진행 줄은 `[Green] SKIP (EditMode 조건 없음)`으로 쓴다.

요청에 넣을 것: 기능 이름, 이슈 번호, 몇 번째 시도인지, `.claude/skills/tdd-green/SKILL.md`를 따르라는 것, 2번째부터는 앞 시도의 `remainingFailures`, 그리고 아래 추가 규칙.

- 「테스트끼리 부딪칠 때」로 가야 하면 테스트를 고치지 말고 STOP으로 끝낸다.
- 테스트 파일은 고치지 않는다. 고쳐야만 통과하면 STOP이다.
- 한 번의 시도 안에서 tdd-green의 「최대 5번 고치기」를 다 썼는데도 실패가 남으면 `RETRY`로 끝낸다.

```json
{
  "stage": "green",
  "status": "OK",
  "issue": 2,
  "attempt": 1,
  "failedBefore": 13,
  "failedAfter": 0,
  "remainingFailures": [],
  "totalTests": { "total": 63, "passed": 63 },
  "testFilesModified": false,
  "files": [
    "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs",
    "Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs",
    "docs/features/attendance/issue-2.md"
  ],
  "reason": null
}
```

`RETRY`일 때는 `remainingFailures`에 `{"test": "테스트 이름", "message": "실패 메시지"}`를 넣는다.

STOP 조건:
- 3번째 시도도 `RETRY`다(「Green 3번 실패」)
- 테스트를 고쳐야 통과한다, 또는 테스트끼리 부딪친다
- `testFilesModified`가 `true`다
- 전에 통과하던 테스트가 깨졌고 되돌려도 돌아오지 않는다
- 씬, 프리팹, 에셋을 고쳐야 통과한다

### 4. 완료 조건 검증 (ac-verifier)

요청에 넣을 것: 기능 이름, 이슈 번호, 3단계 `files`(Green을 건너뛰었으면 비움), 마지막 테스트 실행 결과(`totalTests`), 그리고 아래 추가 규칙.

- `ac-verifier.md`의 출력 형식(✅/⚠️/❌ 글) 대신 아래 JSON으로 돌려준다. 판정 기준은 그대로 쓴다.
- 「Play로 확인」 조건은 코드만 보고 판정한다. Editor 연결이 없어서 생기는 ⚠️는 `codeReady: true`로 적는다.

```json
{
  "stage": "verify",
  "status": "OK",
  "issue": 2,
  "editMode": [
    { "condition": "Given 처음 상태에서 When D에 TryClaim하면 Then 1일차를 받는다", "result": "met", "evidence": "AttendanceTests.처음_상태에서_D에_받으면_1일차다 / Attendance.cs:42", "missing": null }
  ],
  "play": [
    { "condition": "Given 처음 상태에서, When ClaimButton을 누르면, Then 젬 10이 오른다.", "codeReady": true, "evidence": "UI_AttendancePopup.cs:31", "editorWiring": "ClaimButton을 _claimButton 칸에 연결", "whatToSee": "ClaimButton을 누르면 젬이 10 오르고 버튼이 비활성이 된다" }
  ],
  "suggestedScenarios": ["- [ ] [경계] `Attendance.TryClaim` — D-1에 받으면 false다"],
  "reason": null
}
```

`result`는 `"met"`, `"partial"`, `"unmet"` 중 하나다.

STOP 조건:
- `editMode` 중 `result`가 `"met"`이 아닌 것이 있다(이유에 조건과 `missing`을 적는다)
- `play` 중 `codeReady`가 `false`인 것이 있다
- `editMode` 개수가 0단계에서 센 EditMode 조건 수와 다르다

`suggestedScenarios`는 STOP 사유가 아니다. 끝날 때 보고에 남긴다.

### 5. Refactor (tdd-refactor)

요청에 넣을 것: 기능 이름, 이슈 번호, 이번 이슈에서 바뀐 파일 목록(1·2·3단계 `files`의 합), `.claude/skills/tdd-refactor/SKILL.md`를 따르라는 것, 그리고 아래 추가 규칙.

- 3단계 「이번 이슈에서 바뀐 파일 찾기」는 받은 파일 목록으로 대신한다(아직 커밋 전이라 git log로 찾지 않는다).
- 5단계 승인은 「전부」로 스스로 통과한다. 다만 "Editor 연결 다시 필요"인 항목은 적용하지 않고 `skipped`에 넣는다.

```json
{
  "stage": "refactor",
  "status": "OK",
  "issue": 2,
  "proposed": 3,
  "applied": [
    { "item": "[중복] AttendanceManager.cs:40 — 오늘 날짜를 두 번 묻는다", "before": "Today를 메서드마다 호출", "after": "한 번 물어 지역 변수로 쓴다" }
  ],
  "skipped": [
    { "item": "[이름] _rewardTable → _table", "why": "Editor 연결 다시 필요" }
  ],
  "suspectedBugs": [],
  "totalTests": { "total": 63, "passed": 63 },
  "lintPassed": true,
  "files": ["Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs"],
  "reason": null
}
```

STOP 조건:
- 리팩터 뒤 테스트가 깨졌고 되돌려도 돌아오지 않는다
- `totalTests.passed`가 Green 뒤(Green을 건너뛰었으면 Red 앞) 통과 개수보다 적다
- `lintPassed`가 `false`다
- `files`에 이번 이슈 밖의 파일, 테스트 파일, 씬·프리팹·에셋이 있다

`suspectedBugs`는 STOP 사유가 아니다. 끝날 때 보고에 남긴다.

### 6. 커밋 (이 세션)

1. 이번 이슈의 파일 목록을 만든다: 1·2·3·5단계 `files`의 합과, 그 `.cs` 파일의 `.meta`, 새로 생긴 폴더의 `.meta`.
2. `git status --porcelain`의 변경이 모두 그 목록 안에 있는지 본다. 목록 밖의 변경이 있으면 STOP(「이번 이슈 밖의 변경」, 파일 목록).
3. 목록의 파일만 `git add <파일들>`로 스테이징한다. `git add .`나 `git add -A`는 쓰지 않는다.
4. `git diff --cached --name-only`로 스테이징 목록을 확인한다.
5. 커밋한다. 메시지 첫 줄은 `feat: {기능 이름} 이슈 N {issues.md의 이슈 제목}` 꼴이다(예: `feat: 출석 이슈 2 오늘 보상 받기`). 기능 이름은 `issues.md` 첫 줄 제목에서 가져온다. 본문에 단계별 결과 한 줄씩과 Co-Authored-By 줄을 붙인다.
6. pre-commit 훅(lint)이나 commit-msg 훅이 막으면 고치지 말고 STOP(「커밋 훅 실패」, 훅 출력 앞부분).

## STOP 처리

어느 단계든 STOP이면 이렇게 하고 끝낸다. 사람에게 묻지 않는다.

1. `docs/features/{기능}/issue-{N}.md` 끝에 「자율 루프 STOP」 절을 더한다. 절이 이미 있으면 그 아래에 항목을 더한다.

   ```
   ## 자율 루프 STOP

   - 2026-12-08 [Red] 그 밖의 실패 1개: AttendanceTests.처음_상태에서_... — NullReferenceException (준비 코드)
   ```

   `issue-{N}.md`가 아직 없으면(0단계나 1단계 초반에 STOP) 파일을 만들지 않고 보고에만 적는다.
2. 이미 만든 변경은 되돌리지 않고 커밋하지 않은 채로 둔다. 사람이 보고 이어서 하게 한다.
3. 범위로 돌고 있었으면 다음 이슈는 시작하지 않는다.
4. 끝날 때 보고를 남긴다.

## 끝날 때 보고

이슈마다 아래를 남긴다.

### 단계별 결과 표

```
| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | EditMode 조건 4개, Play 조건 6개 |
| 시나리오 | OK | 14개 (이미 동작 1개) |
| Red | OK | 실패 13개 (구현 없음 11, 아직 안 함 2), 이미 동작 통과 1 |
| Green | OK | 2번째 시도, 실패 13개 → 0개 |
| 검증 | OK | EditMode 4/4 충족 |
| Refactor | OK | 3개 중 2개 적용, 1개 건너뜀(Editor 연결) |
| 커밋 | OK | a1b2c3d feat: 출석 이슈 2 오늘 보상 받기 |
```

STOP한 이슈는 STOP한 단계까지 적고, 그 단계의 결과 칸에 `STOP`과 이유를 적는다.

### 사람이 볼 것

- 「Play로 확인」 목록: 4단계 `play`의 항목마다 "Editor에서 연결할 것"과 "Play에서 볼 것"을 한 줄씩. EditMode 조건이 없어 Red·Green을 건너뛴 이슈는 그 조건도 여기에 넣는다.
- 검증이 제안한 시나리오(`suggestedScenarios`)
- 리팩터가 찾은 버그로 보이는 것(`suspectedBugs`)과 건너뛴 항목(`skipped`)
- 푸시하지 않았다는 것. 범위를 돌았으면 커밋 목록
