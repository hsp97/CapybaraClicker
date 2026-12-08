using System;

// 피버 게이지의 상태를 들고 바꾸는 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;
    private int _pressCount;
    private float _remainingTime;

    // 누름 횟수 ÷ 가득 차는 데 필요한 횟수
    // 피버 중이면 1
    public float GaugeRatio => IsFever ? 1f : (float)_pressCount / _spec.PressesToFull;

    // 피버 중이면 true
    public bool IsFever => _remainingTime > 0f;

    // 피버 중이면 기획 값의 배수, 아니면 1
    public double DamageMultiplier => IsFever ? _spec.DamageMultiplier : 1.0;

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

    // 피버 중이면 false, 아니면 누름 횟수를 올리고 true를 돌려준다. 가득 차면 피버를 시작한다.
    public bool AddPress()
    {
        // 피버 중이면 누름을 모으지 않는다
        if (IsFever)
        {
            return false;
        }

        // 횟수를 하나 올린다
        _pressCount++;

        // 가득 차면 횟수를 비우고 피버를 시작한다
        if (_pressCount >= _spec.PressesToFull)
        {
            _pressCount = 0;
            _remainingTime = _spec.DurationSeconds;
        }

        return true;
    }

    // 시간을 흘려 보내고 피버가 끝난 순간에만 true를 돌려준다.
    public bool Tick(float deltaTime)
    {
        // 피버가 아니면 아무것도 하지 않는다
        if (!IsFever)
        {
            return false;
        }

        // 남은 시간을 줄이고 0 이하가 되면 끝낸다
        _remainingTime -= deltaTime;
        if (_remainingTime <= 0f)
        {
            _remainingTime = 0f;
            return true;
        }

        return false;
    }
}
