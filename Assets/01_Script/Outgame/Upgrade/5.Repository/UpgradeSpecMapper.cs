using System;
using System.Collections.Generic;
using System.Linq;

// 업그레이드 표의 줄(UpgradeSpecRow)을 도메인 기획 값(UpgradeSpec)으로 바꾸는 변환기 (게임 서버와 Supabase 소스가 함께 쓴다)
public static class UpgradeSpecMapper
{
    // 글자를 enum으로 바꿔 도메인 기획 값 한 줄을 만든다 (모르는 글자면 ArgumentException)
    public static UpgradeSpec ToSpec(UpgradeSpecRow row)
    {
        return new UpgradeSpec(
            Enum.Parse<UpgradeType>(row.Type),
            row.Name,
            row.DescriptionFormat,
            Enum.Parse<CurrencyType>(row.CostCurrencyType),
            row.BaseCost,
            row.CostGrowthRate,
            row.EffectPerLevel,
            row.MaxLevel);
    }

    // 받은 줄을 도메인 기획 값으로 바꾸고, 종류 5개가 하나씩 있는지 검사한다 (어긋나면 표 전체를 버린다)
    public static IReadOnlyList<UpgradeSpec> ToSpecs(IReadOnlyList<UpgradeSpecRow> rows)
    {
        if (rows == null || rows.Count == 0)
        {
            throw new InvalidOperationException("업그레이드 기획 값이 비어 있습니다.");
        }

        // 글자를 값으로 바꾸지 못하면 여기서 ArgumentException이 난다
        List<UpgradeSpec> specs = rows.Select(ToSpec).ToList();

        // 종류가 빠지거나 겹치면 UpgradeManager가 멈추므로 미리 막는다
        int expected = Enum.GetValues(typeof(UpgradeType)).Length;
        if (specs.Count != expected || specs.Select(spec => spec.Type).Distinct().Count() != expected)
        {
            throw new InvalidOperationException($"업그레이드 종류 {expected}개가 하나씩 있어야 합니다. (받은 줄 {specs.Count}개)");
        }

        return specs;
    }
}
