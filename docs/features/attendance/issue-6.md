# 이슈 6. 골드·젬을 계정별로 저장

- 기준: [issues.md](issues.md) 이슈 6, [prd.md](prd.md) ADR-5
- 상태: 구현 뒤에 정리한 문서. 재화 저장소는 이미 계정별로 만들어져 있었고(`801494d`), 이 이슈에서 확인 테스트만 더했다(`0b57271`). 자율 루프를 거치지 않았다.

## 시그니처

### `Assets/01_Script/Outgame/Currency/5.Repository/PlayerPrefsCurrencyRepository.cs` (바꾸지 않았다)
```csharp
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    // 키: <이메일>_Currency_<종류>  (예: a@x.com_Currency_Gold). 문자열("R")로 저장한다
    public PlayerPrefsCurrencyRepository(string email);  // null/빈 문자열이면 ArgumentException
    public void Save(Currency balance);                  // PlayerPrefs.Save는 하지 않는다
    public Currency Load(CurrencyType type);             // 없거나 읽을 수 없으면 0
}
```
- 이메일은 `CurrencyManager.Awake`가 `AccountManager.Instance.Email`을 읽어 생성자에 넘긴다. 이메일이 없으면 0으로 채우고 LoginScene을 연다(기존 코드).
- 문서에 적었던 키 `Currency_<이메일>_<종류>`는 코드의 `<이메일>_Currency_<종류>`로 맞췄다.

## 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Currency/PlayerPrefsCurrencyRepositoryTests.cs`(새 파일). 테스트용 이메일 키만 쓰고 끝나면 지우며, 예전 키 `Currency_Gold`는 원래 값으로 되돌린다.

- [x] [이미 동작] [정상] `Load` — 이메일 A로 골드 100을 저장하고 이메일 A로 불러오면 100이다
- [x] [이미 동작] [경계] `Load` — 이메일 A로만 저장하고 이메일 B로 불러오면 0이다
- [x] [이미 동작] [경계] `Load` — 예전 키 `Currency_Gold`에 값이 있어도 이메일 A로 불러오면 0이다(옮기지 않는다)

## Play로 확인

- [x] Given 계정 A로 골드를 모으고 출석 보상으로 젬을 받은 뒤, When 계정 B로 로그인하면, Then B의 HUD 골드·젬은 A의 값과 다르고 젬은 0이다(골드는 오리 자동 공격으로 쌓인 값만 보인다).
- [x] Given 계정 B로 재화를 모은 뒤, When 다시 계정 A로 로그인하면, Then A의 골드와 젬이 그대로 보인다.

## 자율 루프 STOP

- 2026-12-08 [검증] `issues.md` 이슈 6의 Play 기준("B의 HUD 골드와 젬은 0")이 이 문서("오리 자동 공격으로 쌓인 골드는 보일 수 있다")와 어긋났다. 코드는 두 조건 모두 충족(EditMode 3/3 met, Play 2개 codeReady). 해결: 사람의 요청으로 `issues.md`를 실제 동작("B의 HUD 젬은 0이고 골드는 A의 값과 다르다")에 맞췄다.
