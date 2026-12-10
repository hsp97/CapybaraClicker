# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity 6000.3.22f1과 URP 2D Renderer(`Assets/Settings/UniversalRP.asset`, `Renderer2D.asset`)를 기준으로 한다. 씬은 `Assets/00_Scene`의 `LoginScene`(빌드 0번)과 `GameScene`(빌드 1번) 둘이고, 게임은 LoginScene에서 시작한다. 1080×2400은 HUD 캔버스(Canvas Scaler)의 기준 해상도다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장, `피버 모드, 게임 서버 저장`
- 만들지 않는 것: 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 오브젝트 풀링, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account, PlayerId |
| 출석 | AttendanceManager |

## 파일 자리

- 새 에셋은 Assets 아래의 기존 번호 폴더에 둔다. 스크립트는 `Assets/01_Script`, 기획 값은 `Assets/07_Data`에 둔다.
- 프리팹은 `Assets/02_Prefab`의 Ingame(Stage, Capybara, Duck, DamageFloater)과 UI(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다. `Assets/04_Animation`의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- UI ---`, `--- Sound ---` 다섯 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다. Main Camera와 Global Light 2D는 묶음 밖에, BGM은 `--- Sound ---` 아래에 있다. EventSystem은 별도 오브젝트가 아니라 `--- UI ---` 오브젝트 자체에 붙어 있다. `--- Game --- ` 오브젝트 이름은 끝에 공백이 하나 있으니 이름으로 찾을 때 주의한다.
- Stage, Capybara, Duck 프리팹은 `--- Game ---` 아래에 있다. Capybara의 루트에 Box Collider 2D가 있고 자식 Visual에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, Library, Temp, Logs, UserSettings)는 손으로 고치지 않는다. 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고 .meta 파일은 에셋과 함께 관리한다. 열린 Editor는 `unity-editor-mcp` MCP 서버로 조회·조작할 수 있다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF`와 `ONE-Mobile-POP SDF` 에셋을 쓰고 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다(Player 설정 `activeInputHandler: 1`이라 구형 `UnityEngine.Input`은 런타임에 예외가 난다). 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다. uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드를 쓰지 않는다. 단 서버 JSON을 `JsonUtility`로 읽는 DTO와 `TableResponse<T>`는 JSON 키와 이름이 같아야 하므로 public 필드를 쓴다.
- Awake, Update 같은 Unity 메서드에도 private을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- 함수를 나눌 때 재사용하지 않는 코드는 과하게 추상화하지 않는다. 호출 깊이는 1~2단계까지만 나눈다.
- 싱글톤은 `_instance` 필드와 Awake 검사를 클래스마다 직접 쓰지 않고 `Assets/01_Script/Core/SingletonBehaviour.cs`의 `SingletonBehaviour<T>`를 상속해 만든다(예: `public class GameManager : SingletonBehaviour<GameManager>`). 자식에서 Awake가 필요하면 `protected override void Awake()`로 쓰고 먼저 `base.Awake()`를 호출한다.
- 매니저는 UI를 몰라야 한다. 매니저 코드에서 UI 클래스를 참조하거나 UI 메서드를 직접 호출하지 않는다.
- 매니저의 데이터가 바뀌면 `public event Action OnXxxChanged`(예: `GameManager.OnCurrencyChanged`)로 알리고, UI가 이 이벤트를 구독해 스스로 갱신한다(옵저버 패턴). UI는 Update에서 매 프레임 값을 다시 그리지 않는다.
- UI는 `Start`에서 구독하고 처음 값을 한 번 그린 뒤, `OnDestroy`에서 매니저가 남아 있으면 구독을 해제한다.

## 커밋 검사

- Husky.Net pre-commit 훅이 스테이징된 `Assets/01_Script/**/*.cs`를 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`으로 검사하고, 위반이 있으면 커밋을 막는다. 규칙은 `.editorconfig`, 작업 정의는 `.husky/task-runner.json`에 있다.
- commit-msg 훅(`.husky/commit-msg`)은 메시지 첫 줄이 Conventional Commits의 `type: 설명` 형식이 아니면 커밋을 막는다. type은 소문자, 콜론 뒤 공백 한 칸이고 범위 표기(`feat(ui):`)는 쓰지 않는다. git이 만드는 `Merge ...`, `Revert ...` 메시지만 예외다.

| type | 언제 쓰나요 | 예 |
| --- | --- | --- |
| feat | 기능 추가 | feat: 카피바라 클릭 구현 |
| fix | 버그 수정 | fix: 빈 곳을 눌러도 골드가 오르던 문제 수정 |
| refactor | 동작은 그대로 두고 구조 변경 | refactor: 피드백을 컴포넌트로 분리 |
| asset | 그림, 소리, 폰트 | asset: 타이틀 배경 이미지 추가 |
| docs | 문서 | docs: 규칙 파일 갱신 |
| test | 테스트 | test: 재화 규칙 테스트 추가 |
| chore | 설정, 패키지 같은 그 밖의 작업 | chore: 프로젝트 셋업과 규칙 추가 |

- 클론한 뒤 프로젝트 루트에서 한 번 실행해야 훅이 켜진다.

```
dotnet tool restore
dotnet husky install
```

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.
- 기능 개발은 따로 브랜치를 만들지 않고 모두 main 브랜치에서 진행한다. 커밋과 푸시도 main에 한다.
- 커밋할 때 변경사항을 한 번에 묶지 않고 의미 있는 작업 단위(예: 스킬 추가, 카메라 흔들기 피드백)로 나눠 커밋한 뒤 푸시한다. 파일은 `git add .` 대신 작업 단위별로 골라 스테이징하고, 커밋 전에 스테이징된 목록을 확인한다.
- 사용자가 작성한 코드는 확인만 하고 바로 고치지 않는다. 수정하거나 개선할 점이 있으면 먼저 사용자에게 알리고, 승인을 받은 뒤에 고친다. 커밋 검사(린트)에 막히는 경우도 마찬가지다.

## 규칙 파일

- `Assets/01_Script/Ingame` 아래의 C# 파일을 다룰 때는 `.claude/rules/ingame.md`를 따른다.
- `Assets/01_Script/Outgame`과 `Assets/01_Script/UI` 아래의 C# 파일을 다룰 때는 `.claude/rules/outgame.md`를 따른다. 서버에서 표(CSV)를 받는 `Assets/01_Script/Network` 아래 파일과 표 DTO, `I...Source`도 이 파일의 「서버 표 받아오기」를 따른다.
