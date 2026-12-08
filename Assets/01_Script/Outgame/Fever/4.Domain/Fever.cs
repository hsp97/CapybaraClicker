using System;

// 피버 게이지의 상태를 들고 바꾸는 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;
    private int _pressCount;

    // 누름 횟수 ÷ 가득 차는 데 필요한 횟수
    public float GaugeRatio => (float)_pressCount / _spec.PressesToFull;

    // 기획 값으로 만든다. 잘못된 값이면 예외를 던진다.
    public Fever(FeverSpec spec)
    {
        // 기획 값이 비었으면 막는다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        // 누름 횟수가 1보다 작으면 막는다
        if (spec.PressesToFull < 1)
        {
            throw new ArgumentException($"누름 횟수는 1 이상이어야 합니다. 현재 값: {spec.PressesToFull}", nameof(spec));
        }

        // 지속 시간이 0 이하이거나 NaN, 무한대면 막는다
        if (!(spec.DurationSeconds > 0f) || float.IsInfinity(spec.DurationSeconds))
        {
            throw new ArgumentException($"지속 시간은 0보다 큰 유한한 값이어야 합니다. 현재 값: {spec.DurationSeconds}", nameof(spec));
        }

        // 배수가 1보다 작거나 NaN, 무한대면 막는다
        if (!(spec.DamageMultiplier >= 1.0) || double.IsInfinity(spec.DamageMultiplier))
        {
            throw new ArgumentException($"대미지 배수는 1 이상의 유한한 값이어야 합니다. 현재 값: {spec.DamageMultiplier}", nameof(spec));
        }

        // 검사를 통과한 기획 값을 들고 있는다
        _spec = spec;
    }

    // 누름 횟수를 하나 올리고 true를 돌려준다.
    public bool AddPress()
    {
        // 횟수를 하나 올린다
        _pressCount++;
        return true;
    }
}
