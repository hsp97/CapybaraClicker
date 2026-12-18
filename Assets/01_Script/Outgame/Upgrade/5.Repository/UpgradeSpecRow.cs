using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// 업그레이드 기획 값 한 줄 (Supabase T_UPGRADE_SPECS와 게임 서버 /spec가 같은 열 이름을 쓴다, 저장소 계층 밖으로 내보내지 않는다)
// - Supabase SDK는 [Table]/[Column]으로, 게임 서버는 Newtonsoft가 [JsonProperty]로 같은 이름을 읽는다
// - 열 정의만 두고, 도메인 기획 값(UpgradeSpec)으로의 변환은 UpgradeSpecMapper가 맡는다
[Table("T_UPGRADE_SPECS")]
public class UpgradeSpecRow : BaseModel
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
}
