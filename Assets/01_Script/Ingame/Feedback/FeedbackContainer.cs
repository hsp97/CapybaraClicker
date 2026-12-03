using UnityEngine;

// 자신과 자식에 붙은 피드백을 모아 한 번에 재생하는 클래스
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자신과 자식에 붙은 피드백을 모두 찾는다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Play(ClickInfo info)
    {
        // 모은 피드백을 차례로 재생한다
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(info);
        }
    }
}
