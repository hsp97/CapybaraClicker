---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 추가할 때 쓴다. 예: "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기"처럼 카피바라를 때릴 때 나오는 연출을 새로 만들 때.
---

# 피드백 추가

카피바라를 때릴 때 재생되는 새 피드백 컴포넌트(`IFeedback` 구현체)를 하나 만든다.

## 먼저 읽을 것

- `CLAUDE.md`
- `Assets/01_Script/Ingame/Feedback/IFeedback.cs`
- `Assets/01_Script/Ingame/Feedback/FeedbackContainer.cs`
- 같은 폴더의 기존 피드백(`*Feedback.cs`)

## 작업 순서

1. `IFeedback.Play(ClickInfo info)`의 매개변수(`ClickInfo`의 Damage, HitPosition, ClickType)를 확인하고, 새 연출에 필요한 참조와 조절값을 정한다.
2. `Capybara`, `FeedbackContainer`, `IFeedback`, `GameManager`나 기존 피드백을 바꿔야 한다면 파일을 만들기 전에 멈추고, 무엇을 왜 바꿔야 하는지 사용자에게 알린다.
3. `Assets/01_Script/Ingame/Feedback/`에 `<이름>Feedback.cs` 하나만 만든다.
4. 서식 검사와 컴파일을 확인한다.
   - 프로젝트 루트에서 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌린다.
   - Unity Editor(`unity-editor-mcp`)가 연결돼 있으면 다시 컴파일하고 Console에 오류가 없는지 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.

## 구현 규칙

- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않고, 다른 피드백, `Capybara`, `GameManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 둔다. 고정된 참조는 `Awake`에서 한 번 찾는다.
- 같은 대상에 Tween을 다시 시작할 때는 이전 Tween을 끊고(`DOKill`) 기준값으로 되돌린 뒤 시작한다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Debug.LogError` 등으로 드러낸다.
- 씬과 프리팹은 건드리지 않는다.
- 그 밖의 코드 규칙(이름, 한국어 주석, 중괄호 등)은 `CLAUDE.md`를 따른다.

## 보고할 것

- 새 파일 경로와 기존 파일 변경 여부
- 서식 검사 결과와 Console 확인 여부(미확인이면 미확인이라고 적는다)
- 붙일 오브젝트, Inspector에서 연결할 칸, Play 모드에서 보일 동작
