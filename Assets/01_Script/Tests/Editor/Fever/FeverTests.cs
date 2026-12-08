// 피버 엔티티가 게이지 비율과 기획 값 검사 규칙을 지키는지 확인하는 테스트.

using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

public class FeverTests
{
    private const int PressesToFull = 30;
    private const float DurationSeconds = 10f;
    private const double DamageMultiplier = 2;

    [Test]
    public void 처음_만든_상태면_GaugeRatio는_0이다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 게이지 비율을 읽는다.
        float ratio = fever.GaugeRatio;

        // 확인: 0이어야 한다.
        Assert.That(ratio, Is.EqualTo(0f));
    }

    [Test]
    public void 처음_상태에서_AddPress를_한_번_부르면_true를_돌려주고_GaugeRatio는_30분의_1이다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 한 번 누른다.
        bool result = fever.AddPress();

        // 확인: true를 돌려주고 비율은 1/30이어야 한다.
        Assert.That(result, Is.True);
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / 30f).Within(1e-6f));
    }

    [Test]
    public void 처음_상태에서_15번_부르면_GaugeRatio는_0점5다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 15번 누른다.
        PressRepeatedly(fever, 15);

        // 확인: 0.5여야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.5f).Within(1e-6f));
    }

    [Test]
    public void 처음_상태에서_29번_부르면_GaugeRatio는_30분의_29다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 29번 누른다.
        PressRepeatedly(fever, 29);

        // 확인: 29/30이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(29f / 30f).Within(1e-6f));
    }

    [Test]
    public void 처음_상태에서_29번_부르면_매번_true를_돌려준다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 29번 누르며 결과가 모두 true인지 모은다.
        bool allTrue = true;
        for (int i = 0; i < 29; i++)
        {
            allTrue &= fever.AddPress();
        }

        // 확인: 모두 true여야 한다.
        Assert.That(allTrue, Is.True);
    }

    [Test]
    public void 누름_60인_값으로_한_번_부르면_GaugeRatio는_60분의_1이다()
    {
        // 준비: 누름 60인 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec(pressesToFull: 60));

        // 실행: 한 번 누른다.
        fever.AddPress();

        // 확인: 1/60이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / 60f).Within(1e-6f));
    }

    [Test]
    public void 가장_작은_값은_예외_없이_만들어진다()
    {
        // 준비: 누름 1, 시간 0.01, 배수 1인 가장 작은 값을 만든다.
        FeverSpec spec = CreateSpec(pressesToFull: 1, durationSeconds: 0.01f, damageMultiplier: 1);

        // 실행·확인: 만들어도 예외가 나지 않아야 한다.
        Assert.That(() => new Fever(spec), Throws.Nothing);
    }

    [Test]
    public void spec이_null이면_ArgumentNullException을_던진다()
    {
        // 준비·실행: spec 없이 Fever를 만든다.
        TestDelegate create = () => new Fever(null);

        // 확인: ArgumentNullException이 나야 한다.
        Assert.That(create, Throws.TypeOf<ArgumentNullException>());
    }

    [Test]
    public void 누름_0이면_ArgumentException을_던진다()
    {
        // 준비: 누름 0인 값을 만든다.
        FeverSpec spec = CreateSpec(pressesToFull: 0);

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 누름이_음수_1이면_ArgumentException을_던진다()
    {
        // 준비: 누름 -1인 값을 만든다.
        FeverSpec spec = CreateSpec(pressesToFull: -1);

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 시간_0이면_ArgumentException을_던진다()
    {
        // 준비: 시간 0인 값을 만든다.
        FeverSpec spec = CreateSpec(durationSeconds: "0");

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 시간이_음수_1이면_ArgumentException을_던진다()
    {
        // 준비: 시간 -1인 값을 만든다.
        FeverSpec spec = CreateSpec(durationSeconds: "-1");

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 시간이_NaN이면_ArgumentException을_던진다()
    {
        // 준비: 시간 NaN인 값을 만든다.
        FeverSpec spec = CreateSpec(durationSeconds: "NaN");

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 시간이_무한대이면_ArgumentException을_던진다()
    {
        // 준비: 시간 무한대인 값을 만든다.
        FeverSpec spec = CreateSpec(durationSeconds: "Infinity");

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 배수_0점9이면_ArgumentException을_던진다()
    {
        // 준비: 배수 0.9인 값을 만든다.
        FeverSpec spec = CreateSpec(damageMultiplier: "0.9");

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 배수가_NaN이면_ArgumentException을_던진다()
    {
        // 준비: 배수 NaN인 값을 만든다.
        FeverSpec spec = CreateSpec(damageMultiplier: "NaN");

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 배수가_무한대이면_ArgumentException을_던진다()
    {
        // 준비: 배수 무한대인 값을 만든다.
        FeverSpec spec = CreateSpec(damageMultiplier: "Infinity");

        // 실행·확인: Fever를 만들면 ArgumentException이 나야 한다.
        Assert.That(() => new Fever(spec), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void AddPress_처음_상태에서_30번_부르면_30번째에_true를_돌려준다()
    {
        // 준비: 기본 값으로 Fever를 만들고 29번 누른다.
        Fever fever = new Fever(CreateSpec());
        PressRepeatedly(fever, 29);

        // 실행: 30번째로 누른다.
        bool result = fever.AddPress();

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void AddPress_처음_상태에서_30번_부르면_IsFever가_true다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 30번 누른다.
        PressRepeatedly(fever, 30);

        // 확인: 피버 중이어야 한다.
        Assert.That(fever.IsFever, Is.True);
    }

    [Test]
    public void GaugeRatio_처음_상태에서_30번_부르면_1이다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 30번 누른다.
        PressRepeatedly(fever, 30);

        // 확인: 1이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f));
    }

    [Test]
    public void IsFever_처음_상태에서_29번_부르면_false다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 29번 누른다.
        PressRepeatedly(fever, 29);

        // 확인: 피버가 아니어야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void AddPress_피버_중에_부르면_false를_돌려준다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 한 번 더 누른다.
        bool result = fever.AddPress();

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GaugeRatio_피버_중에_AddPress를_부르면_1로_그대로다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 한 번 더 누른다.
        fever.AddPress();

        // 확인: 1 그대로여야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f));
    }

    [Test]
    public void AddPress_피버_중에_30번_더_누르고_피버가_끝나면_GaugeRatio는_0이다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 30번 더 누르고 피버를 끝낸다.
        PressRepeatedly(fever, 30);
        fever.Tick(10f);

        // 확인: 누름이 모이지 않아 0이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
    }

    [Test]
    public void IsFever_피버가_끝난_뒤_29번_누르면_false다()
    {
        // 준비: 피버가 끝난 Fever를 만든다.
        Fever fever = CreateFeverInProgress();
        fever.Tick(10f);

        // 실행: 29번 누른다.
        PressRepeatedly(fever, 29);

        // 확인: 피버가 아니어야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void AddPress_피버가_끝난_뒤_30번_누르면_30번째에_true를_돌려주고_IsFever가_다시_true다()
    {
        // 준비: 피버가 끝난 Fever를 만들고 29번 누른다.
        Fever fever = CreateFeverInProgress();
        fever.Tick(10f);
        PressRepeatedly(fever, 29);

        // 실행: 30번째로 누른다.
        bool result = fever.AddPress();

        // 확인: true를 돌려주고 다시 피버 중이어야 한다.
        Assert.That(result, Is.True);
        Assert.That(fever.IsFever, Is.True);
    }

    [Test]
    public void GaugeRatio_피버가_끝난_뒤_AddPress를_부르면_30분의_1부터_다시_찬다()
    {
        // 준비: 피버가 끝난 Fever를 만든다.
        Fever fever = CreateFeverInProgress();
        fever.Tick(10f);

        // 실행: 한 번 누른다.
        fever.AddPress();

        // 확인: 1/30이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / 30f).Within(1e-6f));
    }

    [Test]
    public void Tick_피버_중에_10f를_부르면_true를_돌려준다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 10초를 흘린다.
        bool result = fever.Tick(10f);

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void IsFever_피버_중에_Tick_10f를_부르면_false가_된다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 10초를 흘린다.
        fever.Tick(10f);

        // 확인: 피버가 아니어야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void GaugeRatio_피버_중에_Tick_10f를_부르면_0이_된다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 10초를 흘린다.
        fever.Tick(10f);

        // 확인: 0이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
    }

    [Test]
    public void Tick_피버_중에_9점9f를_부르면_false를_돌려준다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 9.9초를 흘린다.
        bool result = fever.Tick(9.9f);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void IsFever_피버_중에_Tick_9점9f를_부르면_true로_그대로다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 9.9초를 흘린다.
        fever.Tick(9.9f);

        // 확인: 피버 중 그대로여야 한다.
        Assert.That(fever.IsFever, Is.True);
    }

    [Test]
    public void Tick_피버_중에_4f를_두_번_부르면_두_번_모두_false다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 4초를 두 번 흘린다.
        bool first = fever.Tick(4f);
        bool second = fever.Tick(4f);

        // 확인: 두 번 모두 false여야 한다.
        Assert.That(first, Is.False);
        Assert.That(second, Is.False);
    }

    [Test]
    public void Tick_피버_중에_4f를_두_번_부른_뒤_2f를_부르면_true를_돌려준다()
    {
        // 준비: 4초를 두 번 흘린 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();
        fever.Tick(4f);
        fever.Tick(4f);

        // 실행: 2초를 흘린다.
        bool result = fever.Tick(2f);

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void IsFever_피버_중에_Tick_4f_4f_2f를_부르면_false가_된다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 4초, 4초, 2초를 흘린다.
        fever.Tick(4f);
        fever.Tick(4f);
        fever.Tick(2f);

        // 확인: 피버가 아니어야 한다.
        Assert.That(fever.IsFever, Is.False);
    }

    [Test]
    public void Tick_피버가_끝난_직후_1f를_한_번_더_부르면_false다()
    {
        // 준비: 피버가 끝난 Fever를 만든다.
        Fever fever = CreateFeverInProgress();
        fever.Tick(10f);

        // 실행: 1초를 더 흘린다.
        bool result = fever.Tick(1f);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void Tick_피버가_아닌_상태에서_5f를_부르면_false를_돌려준다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 5초를 흘린다.
        bool result = fever.Tick(5f);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GaugeRatio_15번_누른_피버가_아닌_상태에서_Tick_5f를_부르면_0점5로_그대로다()
    {
        // 준비: 15번 누른 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());
        PressRepeatedly(fever, 15);

        // 실행: 5초를 흘린다.
        fever.Tick(5f);

        // 확인: 0.5 그대로여야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.5f).Within(1e-6f));
    }

    [Test]
    public void DamageMultiplier_처음_상태에서는_1이다()
    {
        // 준비: 기본 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());

        // 실행: 대미지 배수를 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 1이어야 한다.
        Assert.That(multiplier, Is.EqualTo(1.0));
    }

    [Test]
    public void DamageMultiplier_피버_중이면_2다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 대미지 배수를 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 2여야 한다.
        Assert.That(multiplier, Is.EqualTo(2.0));
    }

    [Test]
    public void DamageMultiplier_피버_중에_Tick_10f로_피버를_끝내면_1이다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 10초를 흘려 피버를 끝낸다.
        fever.Tick(10f);

        // 확인: 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1.0));
    }

    [Test]
    public void DamageMultiplier_배수_3인_값으로_만든_피버_중이면_3이다()
    {
        // 준비: 배수 3인 값으로 Fever를 만들고 30번 눌러 피버 중으로 만든다.
        Fever fever = new Fever(CreateSpec(damageMultiplier: "3"));
        PressRepeatedly(fever, PressesToFull);

        // 실행: 대미지 배수를 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 3이어야 한다.
        Assert.That(multiplier, Is.EqualTo(3.0));
    }

    [Test]
    public void DamageMultiplier_29번_누른_상태면_1이다()
    {
        // 준비: 기본 값으로 Fever를 만들고 29번 누른다.
        Fever fever = new Fever(CreateSpec());
        PressRepeatedly(fever, 29);

        // 실행: 대미지 배수를 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 가득 차기 직전이라 1이어야 한다.
        Assert.That(multiplier, Is.EqualTo(1.0));
    }

    [Test]
    public void DamageMultiplier_피버_중에_Tick_9점9f를_부른_뒤에도_2다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 9.9초를 흘린다.
        fever.Tick(9.9f);

        // 확인: 아직 피버 중이라 2여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2.0));
    }

    [Test]
    public void DamageMultiplier_피버_중에_AddPress를_부른_뒤에도_2다()
    {
        // 준비: 피버 중인 Fever를 만든다.
        Fever fever = CreateFeverInProgress();

        // 실행: 한 번 더 누른다.
        fever.AddPress();

        // 확인: 2 그대로여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2.0));
    }

    [Test]
    public void DamageMultiplier_피버가_끝난_뒤_AddPress를_한_번_부르면_1이다()
    {
        // 준비: 피버가 끝난 Fever를 만든다.
        Fever fever = CreateFeverInProgress();
        fever.Tick(10f);

        // 실행: 한 번 누른다.
        fever.AddPress();

        // 확인: 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1.0));
    }

    [Test]
    public void DamageMultiplier_배수_1인_값으로_만든_피버_중이면_1이다()
    {
        // 준비: 배수 1인 값으로 Fever를 만들고 30번 눌러 피버 중으로 만든다.
        Fever fever = new Fever(CreateSpec(damageMultiplier: "1"));
        PressRepeatedly(fever, PressesToFull);

        // 실행: 대미지 배수를 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 1이어야 한다.
        Assert.That(multiplier, Is.EqualTo(1.0));
    }

    [Test]
    public void DamageMultiplier_15번_누른_피버가_아닌_상태에서_Tick_5f를_부른_뒤에도_1이다()
    {
        // 준비: 15번 누른 Fever를 만든다.
        Fever fever = new Fever(CreateSpec());
        PressRepeatedly(fever, 15);

        // 실행: 5초를 흘린다.
        fever.Tick(5f);

        // 확인: 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1.0));
    }

    private static Fever CreateFeverInProgress()
    {
        // 기본 값으로 Fever를 만들고 30번 눌러 피버 중으로 만든다.
        Fever fever = new Fever(CreateSpec());
        PressRepeatedly(fever, PressesToFull);
        return fever;
    }

    private static void PressRepeatedly(Fever fever, int count)
    {
        // 지정한 횟수만큼 누른다.
        for (int i = 0; i < count; i++)
        {
            fever.AddPress();
        }
    }

    private static FeverSpec CreateSpec(
        int pressesToFull = PressesToFull,
        string durationSeconds = null,
        string damageMultiplier = null)
    {
        // FeverSpec은 Inspector 전용 private 필드만 있으므로 직렬화 글자로 값을 채운다.
        string duration = durationSeconds ?? DurationSeconds.ToString(CultureInfo.InvariantCulture);
        string multiplier = damageMultiplier ?? DamageMultiplier.ToString(CultureInfo.InvariantCulture);
        string json = "{"
            + "\"_pressesToFull\":" + pressesToFull + ","
            + "\"_durationSeconds\":" + duration + ","
            + "\"_damageMultiplier\":" + multiplier
            + "}";

        // 글자에서 기획 값을 만들어 돌려준다.
        return JsonUtility.FromJson<FeverSpec>(json);
    }

    private static FeverSpec CreateSpec(int pressesToFull, float durationSeconds, double damageMultiplier)
    {
        // 숫자 값을 글자로 바꿔 글자 버전에 넘긴다.
        return CreateSpec(
            pressesToFull,
            durationSeconds.ToString(CultureInfo.InvariantCulture),
            damageMultiplier.ToString(CultureInfo.InvariantCulture));
    }
}
