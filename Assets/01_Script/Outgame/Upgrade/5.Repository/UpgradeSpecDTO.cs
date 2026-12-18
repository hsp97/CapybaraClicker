using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// 업그레이드 기획 값 한 줄 (게임 서버 /spec와 Supabase T_UPGRADE_SPECS가 함께 쓰는 DTO, 이 계층 밖으로 내보내지 않는다)
// - 게임 서버는 Newtonsoft가 [JsonProperty]로, Supabase SDK는 [Table]/[Column]으로 같은 이름을 읽는다
[Table("T_UPGRADE_SPECS")]
public class UpgradeSpecDTO : BaseModel
{
    [PrimaryKey("f_type", true)]
    [JsonProperty("f_type")]
    public string Type { get; set; }

    [Column("f_name")]
    [JsonProperty("f_name")]
    public string Name { get; set; }

    [Column("f_description_format")]
    [JsonProperty("f_description_format")]
    public string DescriptionFormat { get; set; }

    [Column("f_cost_currency_type")]
    [JsonProperty("f_cost_currency_type")]
    public string CostCurrencyType { get; set; }

    [Column("f_base_cost")]
    [JsonProperty("f_base_cost")]
    public double BaseCost { get; set; }

    [Column("f_cost_growth_rate")]
    [JsonProperty("f_cost_growth_rate")]
    public double CostGrowthRate { get; set; }

    [Column("f_effect_per_level")]
    [JsonProperty("f_effect_per_level")]
    public double EffectPerLevel { get; set; }

    [Column("f_max_level")]
    [JsonProperty("f_max_level")]
    public int MaxLevel { get; set; }

    // 글자를 enum으로 바꿔 도메인 기획 값을 만든다 (모르는 글자면 ArgumentException)
    public UpgradeSpec ToSpec()
    {
        return new UpgradeSpec(
            Enum.Parse<UpgradeType>(Type),
            Name,
            DescriptionFormat,
            Enum.Parse<CurrencyType>(CostCurrencyType),
            BaseCost,
            CostGrowthRate,
            EffectPerLevel,
            MaxLevel);
    }

    // 받은 줄을 도메인 기획 값으로 바꾸고, 종류 5개가 하나씩 있는지 검사한다 (어긋나면 표 전체를 버린다)
    public static IReadOnlyList<UpgradeSpec> ToSpecs(IReadOnlyList<UpgradeSpecDTO> rows)
    {
        if (rows == null || rows.Count == 0)
        {
            throw new InvalidOperationException("업그레이드 기획 값이 비어 있습니다.");
        }

        // 글자를 값으로 바꾸지 못하면 여기서 ArgumentException이 난다
        List<UpgradeSpec> specs = rows.Select(row => row.ToSpec()).ToList();

        // 종류가 빠지거나 겹치면 UpgradeManager가 멈추므로 미리 막는다
        int expected = Enum.GetValues(typeof(UpgradeType)).Length;
        if (specs.Count != expected || specs.Select(spec => spec.Type).Distinct().Count() != expected)
        {
            throw new InvalidOperationException($"업그레이드 종류 {expected}개가 하나씩 있어야 합니다. (받은 줄 {specs.Count}개)");
        }

        return specs;
    }
}
