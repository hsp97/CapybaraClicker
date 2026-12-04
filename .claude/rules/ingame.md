---
paths:
  - "Assets/01_Script/Ingame/**"
---

# 인게임 구조

때리기 한 번의 흐름은 다음과 같다.

```
Clicker(손 클릭) ─┐
                  ├─> Capybara.Hit(damage, hitPosition, clickType)
AutoClicker(오리) ─┘        ├─> CurrencyManager.AddCurrency(골드 damage)
                            └─> FeedbackContainer.Play(ClickInfo)
                                    └─> 모든 IFeedback.Play(ClickInfo)
```

| 스크립트 | 위치(GameScene) | 하는 일 |
| --- | --- | --- |
| `Clicker` | `--- Click ---/Clicker` | `Pointer.current`의 누름이 끝난 자리를 월드 좌표로 바꿔 `Physics2D.OverlapPoint`로 카피바라를 찾고, `UpgradeManager.ClickPower`와 누른 자리, `ClickType.Manual`로 `Hit`을 부른다. |
| `AutoClicker` | `--- Game ---/Duck` | `_interval`초마다 `UpgradeManager.AutoPower`와 카피바라 위치, `ClickType.Auto`로 `Hit`을 부른다. |
| `Capybara` | `--- Game ---/Capybara` | `Hit`에서 `CurrencyManager`로 골드를 더하고 `ClickInfo`를 만들어 `FeedbackContainer`에 넘긴다. |
| `ClickInfo` | `Ingame/Click/ClickInfo.cs` | 때리기 한 번의 정보(Damage, HitPosition, ClickType)를 담는 읽기 전용 구조체. `ClickType`은 `Manual`, `Auto`다. |
| `FeedbackContainer` | Capybara 루트 | `Awake`에서 자신과 자식의 `IFeedback`을 모두 모아 두고, `Play`에서 차례로 재생한다. |
| `IFeedback` 구현체 | Capybara 루트와 자식 | `Play(ClickInfo)`에서 연출만 한다. 아래 표 참고. |
| `DamageFloater` | `02_Prefab/Ingame/DamageFloater` 프리팹 | `Show(ClickInfo)`로 대미지 숫자를 튀어나오게 띄우고, 위로 오르며 흐려진 뒤 스스로 지운다. `IFeedback`이 아니다. |

| 피드백 | 붙은 곳 | 연출 |
| --- | --- | --- |
| `ScaleFeedback` | Capybara/Visual | 펀치 스케일로 움찔한다. |
| `FlashFeedback` | Capybara/Visual | 스프라이트 색을 잠깐 바꿨다가 되돌린다. |
| `SoundFeedback` | Capybara/`--- Sound ---` | AudioSource의 클립을 랜덤 피치로 재생한다. |
| `CameraShakeFeedback` | Capybara | 손 클릭일 때만 메인 카메라를 흔든다. |
| `DamageFloaterFeedback` | Capybara | 맞은 자리에 랜덤 오프셋을 더해 DamageFloater 프리팹을 만들고 `Show`를 부른다. |
| `EffectFeedback` | Capybara | 맞은 자리에 파티클 이펙트 프리팹을 만들어 재생하고 끝나면 지운다. 2D 화면에 맞게 Order in Layer와 회전을 더한다. |

- 새 피드백은 `IFeedback`을 구현해 `Assets/01_Script/Ingame/Feedback/`에 두고, Capybara 루트나 자식에 붙인다. `FeedbackContainer`가 자동으로 찾으므로 `Capybara`나 `FeedbackContainer`는 고치지 않는다. 절차는 `.claude/skills/add-feedback` 스킬을 따른다.
- 피드백은 연출만 하고 게임 데이터를 바꾸지 않는다. 재화와 업그레이드를 다루는 규칙은 `.claude/rules/outgame.md`를 따른다.
- 피드백이 만드는 프리팹은 Inspector 칸에 프로젝트의 프리팹 에셋을 연결한다. 씬에 놓인 오브젝트를 연결하지 않는다.
- 오브젝트 풀링은 범위 밖이다. 대미지 숫자와 이펙트는 `Instantiate`로 만들고 끝나면 `Destroy`한다.
- 그리는 순서(Order in Layer)는 Sky 0, Spa 1, Bubble·Leaf 5, 카피바라 Visual 10, Duck 11이다. 카피바라 앞에 보여야 하는 연출은 10보다 크게 둔다.
