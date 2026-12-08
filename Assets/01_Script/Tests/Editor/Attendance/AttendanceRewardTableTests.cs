// 출석 보상 표가 줄 수, 종류, 수량 규칙을 지키고 일차별 보상을 돌려주는지 확인하는 테스트.

using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class AttendanceRewardTableTests
{
    // 기획 표: 1일차 젬 10, 2일차 젬 20, 3일차 골드 1,000,000, 4일차 젬 50, 5일차 젬 100, 6일차 젬 500, 7일차 젬 1000
    private static readonly CurrencyType[] PlanTypes =
    {
        CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gold, CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gem,
    };

    private static readonly string[] PlanAmounts = { "10", "20", "1000000", "50", "100", "500", "1000" };

    private readonly List<Object> _createdTables = new List<Object>();

    [TearDown]
    public void TearDown()
    {
        // 테스트가 만든 테이블 에셋 인스턴스를 지운다.
        foreach (Object table in _createdTables)
        {
            Object.DestroyImmediate(table);
        }

        _createdTables.Clear();
    }

    [Test]
    public void 직렬화_값이_젬_10인_줄이면_Type은_Gem_Amount는_10이다()
    {
        // 준비: 젬 10인 줄을 직렬화 글자로 만든다.
        AttendanceReward reward = JsonUtility.FromJson<AttendanceReward>(RewardJson((int)CurrencyType.Gem, "10"));

        // 실행: 종류와 수량을 읽는다.
        CurrencyType type = reward.Type;
        double amount = reward.Amount;

        // 확인: 젬 10이어야 한다.
        Assert.That((type, amount), Is.EqualTo((CurrencyType.Gem, 10d)));
    }

    [Test]
    public void 기획_표_7줄이면_예외를_던지지_않는다()
    {
        // 준비: 기획 표 7줄로 테이블을 만든다.
        AttendanceRewardTableSO table = CreatePlanTable();

        // 실행·확인: 검사가 예외 없이 끝나야 한다.
        Assert.That(() => table.Validate(), Throws.Nothing);
    }

    [Test]
    public void 줄이_0개이면_InvalidOperationException을_던진다()
    {
        // 준비: 줄이 없는 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(new int[0], new string[0]);

        // 실행·확인: 줄 수가 틀렸다는 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void Validate_7줄_중_한_줄의_수량이_0보다_큰_가장_작은_값_doubleEpsilon이면_예외를_던지지_않는다()
    {
        // 준비: 기획 표에서 3일차 수량만 아주 작은 양수로 바꾼다. JsonUtility는 double.Epsilon을 0으로 읽으므로 1e-300을 쓴다.
        AttendanceRewardTableSO table = CreatePlanTableWithAmount(3, "1e-300");
        Assume.That(table.GetReward(3).Amount, Is.GreaterThan(0d));

        // 실행·확인: 검사가 예외 없이 끝나야 한다.
        Assert.That(() => table.Validate(), Throws.Nothing);
    }

    [Test]
    public void Validate_7줄_중_한_줄의_수량이_doubleMaxValue이면_예외를_던지지_않는다()
    {
        // 준비: 기획 표에서 3일차 수량만 double.MaxValue로 바꾼다.
        AttendanceRewardTableSO table = CreatePlanTableWithAmount(3, double.MaxValue.ToString("R", CultureInfo.InvariantCulture));

        // 실행·확인: 검사가 예외 없이 끝나야 한다.
        Assert.That(() => table.Validate(), Throws.Nothing);
    }

    [Test]
    public void 줄이_6개이면_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표의 앞 6줄로 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(ToInts(PlanTypes, 6), Take(PlanAmounts, 6));

        // 실행·확인: 줄 수가 틀렸다는 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void 줄이_8개이면_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표 7줄 뒤에 젬 10인 줄을 하나 더한다.
        List<int> types = new List<int>(ToInts(PlanTypes, 7)) { (int)CurrencyType.Gem };
        List<string> amounts = new List<string>(PlanAmounts) { "10" };
        AttendanceRewardTableSO table = CreateTable(types.ToArray(), amounts.ToArray());

        // 실행·확인: 줄 수가 틀렸다는 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void Validate_3일차_수량이_0이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 3일차 수량만 0으로 바꾼다.
        AttendanceRewardTableSO table = CreatePlanTableWithAmount(3, "0");

        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void Validate_3일차_수량이_음수_1이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 3일차 수량만 -1로 바꾼다.
        AttendanceRewardTableSO table = CreatePlanTableWithAmount(3, "-1");

        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void Validate_3일차_수량이_doublePositiveInfinity이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 3일차 수량만 무한대로 바꾸고, 직렬화 글자를 제대로 읽었는지 미리 확인한다.
        AttendanceRewardTableSO table = CreatePlanTableWithAmount(3, "Infinity");
        Assume.That(JsonUtility.ToJson(table), Does.Contain("Infinity"));

        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void Validate_3일차_수량이_doubleNaN이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 3일차 수량만 NaN으로 바꾸고, 직렬화 글자를 제대로 읽었는지 미리 확인한다.
        AttendanceRewardTableSO table = CreatePlanTableWithAmount(3, "NaN");
        Assume.That(JsonUtility.ToJson(table), Does.Contain("NaN"));

        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void Validate_5일차_종류가_CurrencyTypeCount이면_메시지에_5일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 5일차 종류만 Count로 바꾼다.
        AttendanceRewardTableSO table = CreatePlanTableWithType(5, (int)CurrencyType.Count);

        // 실행·확인: 5일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("5일차"));
    }

    [Test]
    public void Validate_5일차_종류가_정의되지_않은_값_99이면_메시지에_5일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 5일차 종류만 정의되지 않은 값 99로 바꾼다.
        AttendanceRewardTableSO table = CreatePlanTableWithType(5, 99);

        // 실행·확인: 5일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("5일차"));
    }

    [Test]
    public void Validate_마지막_줄인_7일차_수량이_0이면_메시지에_7일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 마지막 줄인 7일차 수량만 0으로 바꾼다.
        AttendanceRewardTableSO table = CreatePlanTableWithAmount(7, "0");

        // 실행·확인: 7일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("7일차"));
    }

    [Test]
    public void Validate_첫_줄인_1일차_종류가_CurrencyTypeCount이면_메시지에_1일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 첫 줄인 1일차 종류만 Count로 바꾼다.
        AttendanceRewardTableSO table = CreatePlanTableWithType(1, (int)CurrencyType.Count);

        // 실행·확인: 1일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("1일차"));
    }

    [Test]
    public void Validate_3일차_수량이_doubleNegativeInfinity이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표에서 3일차 수량만 음의 무한대로 바꾸고, 직렬화 글자를 제대로 읽었는지 미리 확인한다.
        AttendanceRewardTableSO table = CreatePlanTableWithAmount(3, "-Infinity");
        Assume.That(JsonUtility.ToJson(table), Does.Contain("-Infinity"));

        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => table.Validate(), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void 기획_표에서_1일차를_물으면_젬_10인_Currency를_돌려준다()
    {
        // 준비: 기획 표로 테이블을 만든다.
        AttendanceRewardTableSO table = CreatePlanTable();

        // 실행: 1일차 보상을 묻는다.
        Currency reward = table.GetReward(1);

        // 확인: 젬 10이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 기획_표에서_2일차를_물으면_젬_20인_Currency를_돌려준다()
    {
        // 준비: 기획 표로 테이블을 만든다.
        AttendanceRewardTableSO table = CreatePlanTable();

        // 실행: 2일차 보상을 묻는다.
        Currency reward = table.GetReward(2);

        // 확인: 젬 20이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
    }

    [Test]
    public void 기획_표에서_3일차를_물으면_골드_1000000인_Currency를_돌려준다()
    {
        // 준비: 기획 표로 테이블을 만든다.
        AttendanceRewardTableSO table = CreatePlanTable();

        // 실행: 3일차 보상을 묻는다.
        Currency reward = table.GetReward(3);

        // 확인: 골드 1,000,000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 1000000)));
    }

    [Test]
    public void 기획_표에서_마지막_칸인_7일차를_물으면_젬_1000인_Currency를_돌려준다()
    {
        // 준비: 기획 표로 테이블을 만든다.
        AttendanceRewardTableSO table = CreatePlanTable();

        // 실행: 7일차 보상을 묻는다.
        Currency reward = table.GetReward(7);

        // 확인: 젬 1000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    [Test]
    public void GetReward_0일차를_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 기획 표로 테이블을 만든다.
        AttendanceRewardTableSO table = CreatePlanTable();

        // 실행·확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.That(() => table.GetReward(0), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void GetReward_8일차를_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 기획 표로 테이블을 만든다.
        AttendanceRewardTableSO table = CreatePlanTable();

        // 실행·확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.That(() => table.GetReward(8), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    private AttendanceRewardTableSO CreatePlanTable()
    {
        // 기획 표 그대로 테이블을 만든다.
        return CreateTable(ToInts(PlanTypes, 7), PlanAmounts);
    }

    private AttendanceRewardTableSO CreatePlanTableWithAmount(int day, string amount)
    {
        // 기획 표를 복사해 day일차 수량만 바꾼다.
        string[] amounts = (string[])PlanAmounts.Clone();
        amounts[day - 1] = amount;

        // 바꾼 표로 테이블을 만든다.
        return CreateTable(ToInts(PlanTypes, 7), amounts);
    }

    private AttendanceRewardTableSO CreatePlanTableWithType(int day, int type)
    {
        // 기획 표를 복사해 day일차 종류만 바꾼다.
        int[] types = ToInts(PlanTypes, 7);
        types[day - 1] = type;

        // 바꾼 표로 테이블을 만든다.
        return CreateTable(types, PlanAmounts);
    }

    private AttendanceRewardTableSO CreateTable(int[] types, string[] amounts)
    {
        // AttendanceRewardTableSO는 Inspector 전용 private 필드만 있으므로 직렬화 글자로 줄을 채운다.
        string[] rows = new string[types.Length];
        for (int i = 0; i < types.Length; i++)
        {
            rows[i] = RewardJson(types[i], amounts[i]);
        }

        // 빈 테이블을 만들어 글자를 덮어쓴다.
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite("{\"_rewards\":[" + string.Join(",", rows) + "]}", table);

        // TearDown에서 지우도록 모아 둔다.
        _createdTables.Add(table);
        return table;
    }

    private static string RewardJson(int type, string amount)
    {
        // 한 줄의 직렬화 글자를 만든다.
        return "{\"_type\":" + type + ",\"_amount\":" + amount + "}";
    }

    private static int[] ToInts(CurrencyType[] types, int count)
    {
        // 앞에서 count개의 종류를 정수로 바꾼다.
        int[] result = new int[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = (int)types[i];
        }

        return result;
    }

    private static string[] Take(string[] values, int count)
    {
        // 앞에서 count개를 복사한다.
        string[] result = new string[count];
        Array.Copy(values, result, count);
        return result;
    }
}
