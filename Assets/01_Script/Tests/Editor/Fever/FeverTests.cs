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
