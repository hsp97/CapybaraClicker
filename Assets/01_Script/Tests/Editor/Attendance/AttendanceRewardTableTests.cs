// 출석 보상 표가 줄 수, 종류, 수량 규칙을 지키고 일차별 보상을 돌려주는지 확인하는 테스트.

using System;
using System.Collections.Generic;
using NUnit.Framework;

public class AttendanceRewardTableTests
{
    // 기획 표: 1일차 젬 10, 2일차 젬 20, 3일차 골드 1,000,000, 4일차 젬 50, 5일차 젬 100, 6일차 젬 500, 7일차 젬 1000
    private static readonly CurrencyType[] PlanTypes =
    {
        CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gold, CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gem,
    };

    private static readonly double[] PlanAmounts = { 10, 20, 1000000, 50, 100, 500, 1000 };

    [Test]
    public void 직렬화_값이_젬_10인_줄이면_Type은_Gem_Amount는_10이다()
    {
        // 준비·실행: 젬 10인 줄을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Gem, 10);

        // 확인: 젬 10이어야 한다.
        Assert.That((reward.Type, reward.Amount), Is.EqualTo((CurrencyType.Gem, 10d)));
    }

    [Test]
    public void 기획_표_7줄이면_예외를_던지지_않는다()
    {
        // 실행·확인: 기획 표 7줄로 표를 만들 때 예외가 없어야 한다.
        Assert.That(() => CreatePlanTable(), Throws.Nothing);
    }

    [Test]
    public void 줄이_0개이면_InvalidOperationException을_던진다()
    {
        // 실행·확인: 줄이 없는 표는 줄 수가 틀렸다는 예외가 나야 한다.
        Assert.That(() => CreateTable(new CurrencyType[0], new double[0]), Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void Validate_7줄_중_한_줄의_수량이_0보다_큰_가장_작은_값_doubleEpsilon이면_예외를_던지지_않는다()
    {
        // 실행·확인: 3일차 수량만 0보다 큰 가장 작은 값이어도 예외가 없어야 한다.
        Assert.That(() => CreatePlanTableWithAmount(3, double.Epsilon), Throws.Nothing);
    }

    [Test]
    public void Validate_7줄_중_한_줄의_수량이_doubleMaxValue이면_예외를_던지지_않는다()
    {
        // 실행·확인: 3일차 수량만 double.MaxValue여도 예외가 없어야 한다.
        Assert.That(() => CreatePlanTableWithAmount(3, double.MaxValue), Throws.Nothing);
    }

    [Test]
    public void 줄이_6개이면_InvalidOperationException을_던진다()
    {
        // 실행·확인: 기획 표의 앞 6줄만으로는 줄 수가 틀렸다는 예외가 나야 한다.
        Assert.That(() => CreateTable(Take(PlanTypes, 6), Take(PlanAmounts, 6)), Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void 줄이_8개이면_InvalidOperationException을_던진다()
    {
        // 준비: 기획 표 7줄 뒤에 젬 10인 줄을 하나 더한다.
        List<CurrencyType> types = new List<CurrencyType>(PlanTypes) { CurrencyType.Gem };
        List<double> amounts = new List<double>(PlanAmounts) { 10 };

        // 실행·확인: 줄 수가 틀렸다는 예외가 나야 한다.
        Assert.That(() => CreateTable(types.ToArray(), amounts.ToArray()), Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void Validate_3일차_수량이_0이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithAmount(3, 0), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void Validate_3일차_수량이_음수_1이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithAmount(3, -1), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void Validate_3일차_수량이_doublePositiveInfinity이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithAmount(3, double.PositiveInfinity), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void Validate_3일차_수량이_doubleNaN이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithAmount(3, double.NaN), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void Validate_5일차_종류가_CurrencyTypeCount이면_메시지에_5일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 5일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithType(5, CurrencyType.Count), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("5일차"));
    }

    [Test]
    public void Validate_5일차_종류가_정의되지_않은_값_99이면_메시지에_5일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 정의되지 않은 값 99도 5일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithType(5, (CurrencyType)99), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("5일차"));
    }

    [Test]
    public void Validate_마지막_줄인_7일차_수량이_0이면_메시지에_7일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 7일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithAmount(7, 0), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("7일차"));
    }

    [Test]
    public void Validate_첫_줄인_1일차_종류가_CurrencyTypeCount이면_메시지에_1일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 1일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithType(1, CurrencyType.Count), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("1일차"));
    }

    [Test]
    public void Validate_3일차_수량이_doubleNegativeInfinity이면_메시지에_3일차가_들어간_InvalidOperationException을_던진다()
    {
        // 실행·확인: 3일차를 적은 예외가 나야 한다.
        Assert.That(() => CreatePlanTableWithAmount(3, double.NegativeInfinity), Throws.TypeOf<InvalidOperationException>().With.Message.Contains("3일차"));
    }

    [Test]
    public void 기획_표에서_1일차를_물으면_젬_10인_Currency를_돌려준다()
    {
        // 준비: 기획 표로 표를 만든다.
        AttendanceRewardTable table = CreatePlanTable();

        // 실행: 1일차 보상을 묻는다.
        Currency reward = table.GetReward(1);

        // 확인: 젬 10이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 기획_표에서_2일차를_물으면_젬_20인_Currency를_돌려준다()
    {
        // 준비: 기획 표로 표를 만든다.
        AttendanceRewardTable table = CreatePlanTable();

        // 실행: 2일차 보상을 묻는다.
        Currency reward = table.GetReward(2);

        // 확인: 젬 20이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
    }

    [Test]
    public void 기획_표에서_3일차를_물으면_골드_1000000인_Currency를_돌려준다()
    {
        // 준비: 기획 표로 표를 만든다.
        AttendanceRewardTable table = CreatePlanTable();

        // 실행: 3일차 보상을 묻는다.
        Currency reward = table.GetReward(3);

        // 확인: 골드 1,000,000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 1000000)));
    }

    [Test]
    public void 기획_표에서_마지막_칸인_7일차를_물으면_젬_1000인_Currency를_돌려준다()
    {
        // 준비: 기획 표로 표를 만든다.
        AttendanceRewardTable table = CreatePlanTable();

        // 실행: 7일차 보상을 묻는다.
        Currency reward = table.GetReward(7);

        // 확인: 젬 1000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    [Test]
    public void GetReward_0일차를_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 기획 표로 표를 만든다.
        AttendanceRewardTable table = CreatePlanTable();

        // 실행·확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.That(() => table.GetReward(0), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void GetReward_8일차를_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 기획 표로 표를 만든다.
        AttendanceRewardTable table = CreatePlanTable();

        // 실행·확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.That(() => table.GetReward(8), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    private static AttendanceRewardTable CreatePlanTable()
    {
        // 기획 표 그대로 표를 만든다.
        return CreateTable(PlanTypes, PlanAmounts);
    }

    private static AttendanceRewardTable CreatePlanTableWithAmount(int day, double amount)
    {
        // 기획 표를 복사해 day일차 수량만 바꾼다.
        double[] amounts = (double[])PlanAmounts.Clone();
        amounts[day - 1] = amount;

        // 바꾼 값으로 표를 만든다.
        return CreateTable(PlanTypes, amounts);
    }

    private static AttendanceRewardTable CreatePlanTableWithType(int day, CurrencyType type)
    {
        // 기획 표를 복사해 day일차 종류만 바꾼다.
        CurrencyType[] types = (CurrencyType[])PlanTypes.Clone();
        types[day - 1] = type;

        // 바꾼 값으로 표를 만든다.
        return CreateTable(types, PlanAmounts);
    }

    private static AttendanceRewardTable CreateTable(CurrencyType[] types, double[] amounts)
    {
        // 종류와 수량을 한 줄씩 묶는다.
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        for (int i = 0; i < types.Length; i++)
        {
            rewards.Add(new AttendanceReward(types[i], amounts[i]));
        }

        // 표를 만든다. 규칙에 어긋나면 여기서 예외가 난다.
        return new AttendanceRewardTable(rewards);
    }

    private static T[] Take<T>(T[] values, int count)
    {
        // 앞에서 count개를 복사한다.
        T[] result = new T[count];
        Array.Copy(values, result, count);
        return result;
    }
}
