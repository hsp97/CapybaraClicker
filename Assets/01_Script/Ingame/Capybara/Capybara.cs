using UnityEngine;

// 클릭을 하면 카피바라가 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponentInChildren<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        Debug.Log($"대미지 : {damage}");
        CurrencyManager.Instance.AddCurrency(new Currency(CurrencyType.Gold, damage));
        // 손으로 눌렀을 때만 피버 게이지를 올린다
        if (clickType == ClickType.Manual)
        {
            FeverManager.Instance.AddPress();
        }
        // 클릭 정보를 만들어 피드백에 전달한다
        ClickInfo info = new ClickInfo(damage, hitPosition, clickType);
        _feedbackContainer.Play(info);
    }
}
