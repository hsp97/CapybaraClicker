// 플레이어 데이터 변환기(PlayerDataMapper)와 저장소의 젬·재화 저장 규칙을 확인하는 테스트.

using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;

public class PlayerDataTests
{
    // 저장 요청이 올 때마다 그 순간의 데이터를 글자로 남기는 가짜 원격 저장 방식
    private class FakeSource : IPlayerDataSource
    {
        public PlayerData Loaded = new PlayerData();
        public readonly List<string> Saved = new List<string>();

        public UniTask<PlayerData> LoadAsync() => UniTask.FromResult(Loaded);

        public UniTask SaveAsync(PlayerData data)
        {
            Saved.Add(JsonConvert.SerializeObject(data));
            return UniTask.CompletedTask;
        }
    }

    private static PlayerDataRepository CreateLoaded(FakeSource source)
    {
        PlayerDataRepository repository = new PlayerDataRepository(source);
        repository.LoadAsync().GetAwaiter().GetResult();
        return repository;
    }

    [Test]
    public void 변환기로_바꿨다_되돌리면_젬과_업그레이드가_그대로다()
    {
        // 준비: 골드, 젬, 업그레이드가 든 데이터.
        PlayerData data = new PlayerData();
        data.currencies[CurrencyType.Gold] = 12;
        data.currencies[CurrencyType.Gem] = 3;
        data.upgrades[UpgradeType.ClickFlat] = 2;

        // 실행: 변환기로 줄을 만들었다가 다시 도메인 데이터로 바꾼다.
        PlayerData result = PlayerDataMapper.ToPlayerData(PlayerDataMapper.ToRow("user", data));

        // 확인: 값이 그대로여야 한다.
        Assert.That(result.currencies[CurrencyType.Gold], Is.EqualTo(12));
        Assert.That(result.currencies[CurrencyType.Gem], Is.EqualTo(3));
        Assert.That(result.upgrades[UpgradeType.ClickFlat], Is.EqualTo(2));
    }

    [Test]
    public void data가_비어_있으면_빈_데이터가_된다()
    {
        // 실행: Data가 없는 줄을 바꾼다.
        PlayerData result = PlayerDataMapper.ToPlayerData(new PlayerDataRow());

        // 확인: 처음 접속한 유저처럼 비어 있어야 한다.
        Assert.That(result.currencies, Is.Empty);
        Assert.That(result.upgrades, Is.Empty);
    }

    [Test]
    public void 젬을_저장하면_바로_원격에_올라간다()
    {
        // 준비: 불러온 저장소.
        FakeSource source = new FakeSource();
        ICurrencyRepository repository = CreateLoaded(source);

        // 실행: 젬을 저장한다.
        repository.Save(new Currency(CurrencyType.Gem, 5));

        // 확인: 바로 한 번 올라가고 젬 5가 들어 있어야 한다.
        Assert.That(source.Saved.Count, Is.EqualTo(1));
        Assert.That(source.Saved[0], Does.Contain("\"Gem\":5"));
    }

    [Test]
    public void 골드를_저장하면_자동_저장_때까지_올라가지_않는다()
    {
        // 준비: 불러온 저장소.
        FakeSource source = new FakeSource();
        ICurrencyRepository repository = CreateLoaded(source);

        // 실행: 골드만 저장한다.
        repository.Save(new Currency(CurrencyType.Gold, 5));

        // 확인: 아직 원격에 올라가지 않아야 한다.
        Assert.That(source.Saved, Is.Empty);
    }

    [Test]
    public void 불러오기_전에는_저장하지_않는다()
    {
        // 준비: 불러오지 않은 저장소.
        FakeSource source = new FakeSource();
        PlayerDataRepository repository = new PlayerDataRepository(source);

        // 실행: 젬을 저장한다.
        ((ICurrencyRepository)repository).Save(new Currency(CurrencyType.Gem, 5));

        // 확인: 빈 값으로 덮어쓰지 않도록 올라가지 않아야 한다.
        Assert.That(source.Saved, Is.Empty);
    }
}
