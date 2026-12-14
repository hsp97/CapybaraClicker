---
paths:
  - "Assets/01_Script/Outgame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

# 아웃게임 구조

재화, 업그레이드, 계정, 출석처럼 게임 데이터를 들고 저장하는 기능이 모두 따르는 공통 구조다.

## 폴더

```
Assets/01_Script/
├─ UI/<도메인>/              1.Presentation
└─ Outgame/<도메인>/
   ├─ 2.UseCase/
   ├─ 3.Manager/
   ├─ 4.Domain/
   └─ 5.Repository/
```

- 도메인(기능)마다 `Outgame/<도메인>` 폴더를 하나 만들고, 그 안을 번호 붙은 계층 폴더로 나눈다. 쓰지 않는 계층 폴더는 만들지 않는다(예: Currency에는 UseCase가 없다).
- 화면 코드는 `Outgame`이 아니라 `UI/<도메인>`에 두고, 도메인 이름을 Outgame 폴더와 같게 맞춘다.

## 계층

| 계층 | 맡는 일 |
| --- | --- |
| 1.Presentation(UI) | 매니저의 값을 그리고 버튼 입력을 받는다. 규칙이나 계산은 하지 않고, 바꾸는 일은 UseCase나 매니저에 맡긴다. |
| 2.UseCase | "골드로 업그레이드를 산다"처럼 여러 매니저가 함께 움직이는 시나리오 하나를 맡는다. 실행 가능 여부와 실행을 함께 둔다. |
| 3.Manager | 한 도메인의 상태를 들고 바꾸는 유일한 창구다. 시작할 때 저장소에서 불러오고, 바뀔 때마다 저장한 뒤 이벤트로 알린다. |
| 4.Domain | 값 객체, 엔티티, 종류 enum, 기획 값처럼 Unity와 저장 방식을 모르는 규칙과 계산을 둔다. |
| 5.Repository | 도메인 객체를 저장하고 불러온다. 인터페이스와 구현(PlayerPrefs, 게임 서버)을 함께 둔다. |

## 참조 방향

```
UI ─> UseCase ─> Manager ─> Repository
 │                  │           │
 └──────────────────┴───────────┴─> Domain
```

- 위 계층이 아래 계층만 참조한다. 아래 계층은 위를 모른다: 매니저는 UI와 UseCase를, 도메인은 매니저와 저장소를 참조하지 않는다.
- 매니저끼리는 서로 부르지 않는다. 두 도메인이 함께 바뀌어야 하면 UseCase를 만든다.
- 도메인은 다른 도메인의 값 객체와 enum을 쓸 수 있다(예: 업그레이드 비용이 `Currency`다).

예외:

- UI는 값을 읽고 이벤트를 구독할 때 매니저를 바로 참조한다. 바꾸는 일만 UseCase를 거친다(한 매니저로 끝나는 변경이면 매니저를 바로 불러도 된다).
- 인게임 코드는 UseCase 없이 매니저를 바로 부른다. 게임 데이터를 바꾸는 곳은 한 군데로 모은다(예: 골드는 `Capybara.Hit`에서만 더하고, 클릭·자동 파워는 `UpgradeManager`에서 읽기만 한다).

## 구성 요소

| 구성 요소 | 계층 | 지키는 것 |
| --- | --- | --- |
| 값 객체 | 4.Domain | 만든 뒤 바뀌지 않는다. 잘못된 값(음수, NaN, 다른 종류끼리 계산)은 생성자와 연산자에서 예외로 막고, 연산은 새 객체를 돌려준다. 같음은 값으로 판단한다(예: `Currency`). |
| 엔티티 | 4.Domain | 종류나 ID로 구별되고 상태가 바뀐다. 상태는 `TryLevelUp`처럼 이름 있는 메서드로만 바꾸고, 바깥에는 `IReadOnly...` 인터페이스로만 내보낸다. |
| 기획 값 | 4.Domain | `[Serializable]` 클래스와 ScriptableObject 테이블로 Inspector에서 넣고, 코드는 읽기만 한다. 에셋은 `Assets/07_Data`에 둔다. 서버에서 받는 표는 아래 「서버 표 받아오기」를 따른다. |
| 저장소 | 5.Repository | `I...Repository` 인터페이스로 `Save`/`Load`만 내보내고, 매니저는 인터페이스 타입 필드로 들고 있다. 불러온 값이 깨졌으면 기본값으로 바로잡고, 잦은 저장에서는 디스크 쓰기(`PlayerPrefs.Save`)를 하지 않는다. |
| 유스케이스 | 2.UseCase | MonoBehaviour가 아닌 일반 클래스로, UI가 `new`로 만들어 쓴다. `CanExecute`로 버튼 상태를, `Execute`로 실행을 맡고, 실행 전에 `CanExecute`를 다시 확인한다. |
| 매니저 | 3.Manager | `SingletonBehaviour<T>`를 상속하고, `Awake`에서 `Instance != this`면 불러오기를 건너뛴다. 바뀐 종류를 인자로 넘기는 `event Action<T> OnXxxChanged`로 알린다. |

## 서버 표 받아오기

서버가 CSV 파일을 JSON으로 바꿔 주는 표(출석 보상 같은 기획 값)를 게임이 시작할 때 받아 쓰는 구조다. 받는 방법은 공통이고, 표마다 다른 DTO와 변환은 각 도메인이 맡는다.

```
Network/                         공통 (DTO를 모른다)
├─ Config.cs                     서버 ip, port
├─ TableRequest.cs               표 이름으로 JSON 글자를 받아온다
└─ TableResponse.cs              {"count": N, "items": [...]} 껍데기

Outgame/<도메인>/
├─ 3.Manager/                    인터페이스로 표를 받아 들고 있는다
├─ 4.Domain/                     표 클래스 (서버와 DTO를 모른다)
└─ 5.Repository/
   ├─ I<도메인>Source.cs         표를 받아오는 약속
   ├─ Server<도메인>Source.cs    TableRequest로 받아 DTO를 도메인 표로 바꾸는 구현
   └─ <도메인>DTO.cs             서버가 주는 한 줄
```

| 구성 요소 | 자리 | 지키는 것 |
| --- | --- | --- |
| 서버 주소 | `Network/Config.cs` | `const` 값(`Ip`, `Port`)만 둔 구조체. 표 주소는 `http://{Config.Ip}:{Config.Port}/tables/{표 이름}`이고, 표 이름은 서버 `tables/{이름}.csv`의 파일 이름과 같다. |
| 요청 | `Network/TableRequest.cs` | 정적 클래스 `static async Awaitable<string> Get(string name)`. 받은 글자를 그대로 돌려주고, 실패하면 사유를 담은 예외를 던진다. DTO와 도메인을 모르고 콜백을 쓰지 않는다. |
| 응답 껍데기 | `Network/TableResponse.cs` | `TableResponse<T>`의 `count`와 `items`. 모든 표가 같은 모양이고, 개수가 맞지 않으면 응답이 잘린 것으로 본다. |
| DTO | `5.Repository/<도메인>DTO.cs` | `[Serializable]` 클래스. CSV라 필드가 모두 `string`이고, `JsonUtility`가 JSON 키로 읽으므로 필드 이름이 CSV 열 이름과 같은 public 필드다(`_camelCase` 규칙의 예외). DTO는 이 계층 밖으로 내보내지 않는다. |
| 인터페이스 | `5.Repository/I<도메인>Source.cs` | `Awaitable<도메인 표> Load()` 하나. DTO가 아니라 도메인 표를 돌려주고, 실패하면 예외를 던진다. 매니저는 인터페이스 타입 필드로만 들고 있는다. |
| 구현 | `5.Repository/Server<도메인>Source.cs` | `TableRequest.Get`으로 받고 `TableResponse<DTO>`로 읽어 개수를 확인한 뒤 도메인 표를 만든다. 글자를 값으로 바꾸는 부분(수량은 `CultureInfo.InvariantCulture`, 종류는 `Enum.Parse`)은 네트워크 없이 테스트할 수 있게 `public static` 메서드로 따로 둔다. |
| 도메인 표 | `4.Domain` | ScriptableObject가 아닌 일반 클래스. 생성자로 줄 목록을 받아 줄 수, 종류, 수량을 검사하고(어긋나면 `InvalidOperationException`), 만든 뒤 바뀌지 않는다. |
| 매니저 | `3.Manager` | `Awake`에서 인터페이스 구현을 만들고 `_ = Load...()`로 받아온다. 받으면 표를 들고 `OnXxxChanged`로 알리고, 실패하면 `Debug.LogWarning`으로 사유를 남긴 뒤 기본 표 ScriptableObject(`<도메인>RewardTableSO`, `5.Repository`)가 연결되어 있으면 그것을 도메인 표로 바꿔 대신 쓴다. 표를 받기 전에는 값을 내보내지 않고(예: `GetReward`는 예외, `TryClaim`은 `false`), `IsXxxLoaded` 같은 프로퍼티로 UI가 확인하게 한다. |

- 일부만 받은 표는 쓰지 않는다. `count`가 다르거나 글자를 값으로 바꾸지 못하거나 검사에 어긋나면 전체를 버린다.
- UI는 표를 받기 전에 값을 읽지 않는다. `Start`에서 한 번만 읽지 말고, `OnXxxChanged`로 다시 그릴 때 `IsXxxLoaded`를 확인한다.
- Player 설정의 `Allow downloads over HTTP`가 꺼져 있으면 `http://` 요청이 `Insecure connection not allowed`로 막힌다. 개발 중에는 `Allowed in Development builds` 이상으로 켠다.
- 테스트: 도메인 표는 생성자로 직접 만들어 EditMode에서 확인한다. 글자 변환은 `public static` 메서드로 확인한다. `UnityWebRequest`를 부르는 `TableRequest`와 서버 연결은 EditMode 시나리오로 만들지 않고 「Play로 확인」에 둔다. 매니저 쪽 동작이 필요하면 인터페이스의 가짜 구현을 쓴다.
