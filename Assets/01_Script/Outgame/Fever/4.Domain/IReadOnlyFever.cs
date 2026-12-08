// 피버 상태를 읽기만 하는 인터페이스.
public interface IReadOnlyFever
{
    // 게이지 비율(0~1)
    float GaugeRatio { get; }

    // 피버 중이면 true
    bool IsFever { get; }

    // 피버 중이면 FeverSpec.DamageMultiplier, 아니면 1
    double DamageMultiplier { get; }
}
