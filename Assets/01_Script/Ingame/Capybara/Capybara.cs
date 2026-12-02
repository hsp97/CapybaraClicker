using UnityEngine;

// 클릭을 하면 카피바라가 맞고 싶다.
public class Capybara : MonoBehaviour
{

    // 카피바라를 때리는 방법
    // 1. 마우스: 수동클릭
    // 2. 오리: 자동클릭
    // 3. 스페이스바: 클릭
    // 이 모든 것은 상호작용에 의해서 이루어지는데
    // 
    public void Click()
    {

    }

    public void Hit(double damage)
    {
        Debug.Log($"대미지 : {damage}");
        GameManager.Instance.AddCurrency(CurrencyType.Gold, damage);
    }
}
