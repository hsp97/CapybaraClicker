using System;
using UnityEngine;

// 업그레이드 레벨을 계정마다 따로 PlayerPrefs에 정수로 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 모든 키 앞에 붙여 계정마다 저장 자리를 나누는 이메일
    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 계정을 구별할 수 없으므로 막는다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("업그레이드 저장소에는 로그인한 이메일이 필요합니다.", nameof(email));
        }

        _email = email;
    }

    // 업그레이드의 지금 레벨을 저장한다
    public void Save(Upgrade upgrade)
    {
        // 디스크 쓰기(PlayerPrefs.Save)는 하지 않고 Unity가 종료할 때 쓰게 둔다
        PlayerPrefs.SetInt(ToKey(upgrade.Type), upgrade.Level);
    }

    // 기획 값에 저장된 레벨을 얹어 돌려주고, 없으면 레벨 0으로 만든다
    public Upgrade Load(UpgradeSpec spec)
    {
        // 저장된 레벨을 꺼낸다 (없으면 0)
        int level = PlayerPrefs.GetInt(ToKey(spec.Type), 0);

        // 음수는 0으로, 최대 레벨을 넘는 값은 최대 레벨로 맞춘다
        level = Mathf.Clamp(level, 0, spec.MaxLevel);

        // 읽은 레벨로 Upgrade를 만든다
        return new Upgrade(spec, level);
    }

    // 「{이메일}_Upgrade_ClickFlat」 꼴의 키를 만든다
    private string ToKey(UpgradeType type) => $"{_email}_{KeyPrefix}{type}";
}
