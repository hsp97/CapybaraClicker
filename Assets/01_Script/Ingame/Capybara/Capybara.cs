using System;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using UnityEngine;

// 클릭을 하면 카피바라가 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponentInChildren<FeedbackContainer>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"대미지 : {damage}");
        GameManager.Instance.AddCurrency(CurrencyType.Gold, damage);
        _feedbackContainer.Play();
    }
}
