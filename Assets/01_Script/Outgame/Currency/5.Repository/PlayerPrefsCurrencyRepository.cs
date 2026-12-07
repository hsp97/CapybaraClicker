using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    // 재화 종류의 잔액을 저장한다
    public void Save(Currency balance)
    {
        // PlayerPrefs에는 double이 없으므로 손실 없는 문자열로 바꿔 저장한다
        // 클릭마다 불리므로 디스크 쓰기(PlayerPrefs.Save)는 하지 않고 Unity가 종료할 때 쓰게 둔다
        PlayerPrefs.SetString(KeyPrefix + balance.Type, balance.Amount.ToString("R", CultureInfo.InvariantCulture));
    }

    // 재화 종류의 저장된 잔액을 돌려주고, 없거나 읽을 수 없으면 0을 돌려준다
    public Currency Load(CurrencyType type)
    {
        // 저장된 문자열을 꺼낸다
        string saved = PlayerPrefs.GetString(KeyPrefix + type, string.Empty);

        // 숫자로 바꿀 수 없거나 재화가 될 수 없는 값(음수, NaN, 무한대)이면 0으로 둔다
        bool parsed = double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount);
        bool valid = parsed && amount >= 0 && !double.IsInfinity(amount);

        // 읽은 금액을 재화로 묶어 돌려준다
        return new Currency(type, valid ? amount : 0);
    }
}
