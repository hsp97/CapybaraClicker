// 서버 /spec JSON을 업그레이드 기획 값으로 바꾸는 규칙(UpgradeSpecMapper.ToSpecs)을 확인하는 테스트.

using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using NUnit.Framework;

public class ServerUpgradeSpecSourceTests
{
    private const string FiveRowsJson = @"[
        {""f_type"":""ClickFlat"",""f_name"":""귤 간식"",""f_description_format"":""클릭 데미지 {0}"",""f_cost_currency_type"":""Gold"",""f_base_cost"":10,""f_cost_growth_rate"":1.15,""f_effect_per_level"":1,""f_max_level"":100,""f_updated_date"":""2026-12-18""},
        {""f_type"":""ClickPercent"",""f_name"":""온천 힐링"",""f_description_format"":""클릭 데미지 {0}%"",""f_cost_currency_type"":""Gold"",""f_base_cost"":100,""f_cost_growth_rate"":1.2,""f_effect_per_level"":5,""f_max_level"":50,""f_updated_date"":""2026-12-18""},
        {""f_type"":""AutoFlat"",""f_name"":""오리 친구"",""f_description_format"":""오리 친구 데미지 {0}"",""f_cost_currency_type"":""Gold"",""f_base_cost"":50,""f_cost_growth_rate"":1.18,""f_effect_per_level"":1,""f_max_level"":100,""f_updated_date"":""2026-12-18""},
        {""f_type"":""AutoPercent"",""f_name"":""카피바라 모자"",""f_description_format"":""오리 친구 데미지 {0}%"",""f_cost_currency_type"":""Gold"",""f_base_cost"":200,""f_cost_growth_rate"":1.22,""f_effect_per_level"":5,""f_max_level"":50,""f_updated_date"":""2026-12-18""},
        {""f_type"":""AllPercent"",""f_name"":""황금 카피바라"",""f_description_format"":""모든 데미지 {0}%"",""f_cost_currency_type"":""Gem"",""f_base_cost"":10,""f_cost_growth_rate"":1.5,""f_effect_per_level"":10,""f_max_level"":10,""f_updated_date"":""2026-12-18""}
    ]";

    private static List<UpgradeSpecRow> Parse(string json)
    {
        return JsonConvert.DeserializeObject<List<UpgradeSpecRow>>(json);
    }

    [Test]
    public void 다섯_줄이_하나씩_있으면_기획_값으로_바뀐다()
    {
        // 준비: 서버가 주는 5줄 JSON을 읽는다.
        List<UpgradeSpecRow> rows = Parse(FiveRowsJson);

        // 실행: 도메인 기획 값으로 바꾼다.
        IReadOnlyList<UpgradeSpec> specs = UpgradeSpecMapper.ToSpecs(rows);

        // 확인: 5개이고 첫 줄 값이 JSON과 같아야 한다.
        Assert.That(specs.Count, Is.EqualTo(5));
        Assert.That(specs[0].Type, Is.EqualTo(UpgradeType.ClickFlat));
        Assert.That(specs[0].Name, Is.EqualTo("귤 간식"));
        Assert.That(specs[0].BaseCost, Is.EqualTo(10));
        Assert.That(specs[4].CostCurrencyType, Is.EqualTo(CurrencyType.Gem));
    }

    [Test]
    public void 같은_종류가_겹치면_예외가_난다()
    {
        // 준비: 첫 줄을 한 번 더 넣어 6줄(종류 겹침)로 만든다.
        List<UpgradeSpecRow> rows = Parse(FiveRowsJson);
        rows[4] = rows[0];

        // 실행과 확인: 종류가 겹치므로 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => UpgradeSpecMapper.ToSpecs(rows));
    }

    [Test]
    public void 줄이_모자라면_예외가_난다()
    {
        // 준비: 마지막 줄을 뺀 4줄.
        List<UpgradeSpecRow> rows = Parse(FiveRowsJson);
        rows.RemoveAt(4);

        // 실행과 확인: 종류가 빠졌으므로 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => UpgradeSpecMapper.ToSpecs(rows));
    }

    [Test]
    public void 비어_있으면_예외가_난다()
    {
        // 실행과 확인: 빈 목록은 받지 못한 것으로 본다.
        Assert.Throws<InvalidOperationException>(() => UpgradeSpecMapper.ToSpecs(new List<UpgradeSpecRow>()));
    }

    [Test]
    public void 모르는_종류_글자면_예외가_난다()
    {
        // 준비: 첫 줄의 종류를 없는 이름으로 바꾼다.
        List<UpgradeSpecRow> rows = Parse(FiveRowsJson);
        rows[0].Type = "Unknown";

        // 실행과 확인: enum으로 바꾸지 못해 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => UpgradeSpecMapper.ToSpecs(rows));
    }
}
