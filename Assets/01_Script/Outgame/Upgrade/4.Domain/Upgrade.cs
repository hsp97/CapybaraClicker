using System;

// 업그레이드 기획 값 하나와 지금 레벨을 들고, 비용과 효과를 계산하는 엔티티
public class Upgrade : IReadOnlyUpgrade
{
    public UpgradeSpec Spec { get; }
    public int Level { get; private set; }

    // 종류로 서로를 구별한다
    public UpgradeType Type => Spec.Type;

    // 지금 레벨의 비용: 기본 비용 × 비용 증가율^레벨
    public Currency Cost => new Currency(Spec.CostCurrencyType, Spec.BaseCost * Math.Pow(Spec.CostGrowthRate, Level));

    // 지금 효과: 레벨당 효과 × 레벨
    public double Effect => Spec.EffectPerLevel * Level;

    public bool IsMaxLevel => Level >= Spec.MaxLevel;

    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        // 기획 값이 말이 되는지 확인하고, 잘못된 값은 이름을 적어 알린다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        if (!(spec.BaseCost > 0) || double.IsInfinity(spec.BaseCost))
        {
            throw new ArgumentException($"{spec.Type}: 기본 비용은 0보다 큰 유한한 수여야 합니다. (현재 {spec.BaseCost})", nameof(spec));
        }

        if (!(spec.CostGrowthRate > 1) || double.IsInfinity(spec.CostGrowthRate))
        {
            throw new ArgumentException($"{spec.Type}: 비용 증가율은 1보다 큰 유한한 수여야 합니다. (현재 {spec.CostGrowthRate})", nameof(spec));
        }

        if (!(spec.EffectPerLevel > 0) || double.IsInfinity(spec.EffectPerLevel))
        {
            throw new ArgumentException($"{spec.Type}: 레벨당 효과는 0보다 큰 유한한 수여야 합니다. (현재 {spec.EffectPerLevel})", nameof(spec));
        }

        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentException($"{spec.Type}: 최대 레벨은 0보다 커야 합니다. (현재 {spec.MaxLevel})", nameof(spec));
        }

        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"{spec.Type}: 레벨은 0부터 최대 레벨({spec.MaxLevel})까지여야 합니다.");
        }

        Spec = spec;
        Level = level;
    }

    // 레벨을 하나 올린다. 최대 레벨이면 올리지 않고 false를 돌려준다
    public bool TryLevelUp()
    {
        if (IsMaxLevel)
        {
            return false;
        }

        Level++;
        return true;
    }
}
