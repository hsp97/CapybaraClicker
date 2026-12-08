// 재화 저장소가 계정(이메일)마다 따로 저장하고 불러오는지 확인하는 테스트.

using NUnit.Framework;
using UnityEngine;

public class PlayerPrefsCurrencyRepositoryTests
{
    private const string EmailA = "tdd_currency_a@example.com";
    private const string EmailB = "tdd_currency_b@example.com";
    private const string LegacyGoldKey = "Currency_Gold";

    private bool _hadLegacyKey;
    private string _legacyValue;

    [SetUp]
    public void SetUp()
    {
        // 준비: 예전 키 값을 기억해 두고, 테스트용 키가 남아 있지 않게 지운다.
        _hadLegacyKey = PlayerPrefs.HasKey(LegacyGoldKey);
        _legacyValue = PlayerPrefs.GetString(LegacyGoldKey, string.Empty);
        DeleteTestKeys();
    }

    [TearDown]
    public void TearDown()
    {
        // 정리: 테스트용 키를 지우고, 예전 키는 원래 값으로 되돌린다.
        DeleteTestKeys();
        if (_hadLegacyKey)
        {
            PlayerPrefs.SetString(LegacyGoldKey, _legacyValue);
        }
        else
        {
            PlayerPrefs.DeleteKey(LegacyGoldKey);
        }
    }

    // 테스트용 이메일 두 개의 골드 키를 지운다.
    private static void DeleteTestKeys()
    {
        // 정리: 이메일마다 골드 키를 지운다.
        foreach (string email in new[] { EmailA, EmailB })
        {
            PlayerPrefs.DeleteKey($"{email}_Currency_{CurrencyType.Gold}");
        }
    }

    [Test]
    public void Load_이메일_A로_골드_100을_저장하고_불러오면_100이다()
    {
        // 준비: 이메일 A로 골드 100을 저장한다.
        new PlayerPrefsCurrencyRepository(EmailA).Save(new Currency(CurrencyType.Gold, 100));

        // 실행: 이메일 A로 골드를 불러온다.
        Currency loaded = new PlayerPrefsCurrencyRepository(EmailA).Load(CurrencyType.Gold);

        // 확인: 100이어야 한다.
        Assert.That(loaded.Amount, Is.EqualTo(100));
    }

    [Test]
    public void Load_이메일_A로만_골드_100을_저장하고_이메일_B로_불러오면_0이다()
    {
        // 준비: 이메일 A로만 골드 100을 저장한다.
        new PlayerPrefsCurrencyRepository(EmailA).Save(new Currency(CurrencyType.Gold, 100));

        // 실행: 이메일 B로 골드를 불러온다.
        Currency loaded = new PlayerPrefsCurrencyRepository(EmailB).Load(CurrencyType.Gold);

        // 확인: 0이어야 한다.
        Assert.That(loaded.Amount, Is.EqualTo(0));
    }

    [Test]
    public void Load_예전_키_Currency_Gold에_값이_있어도_이메일_A로_불러오면_0이다()
    {
        // 준비: 예전 키에 골드 값을 적어 둔다.
        PlayerPrefs.SetString(LegacyGoldKey, "500");

        // 실행: 이메일 A로 골드를 불러온다.
        Currency loaded = new PlayerPrefsCurrencyRepository(EmailA).Load(CurrencyType.Gold);

        // 확인: 옮기지 않으므로 0이어야 한다.
        Assert.That(loaded.Amount, Is.EqualTo(0));
    }
}
