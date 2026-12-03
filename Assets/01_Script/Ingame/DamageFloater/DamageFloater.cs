using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 튀어나오게 띄우고, 위로 오르며 흐려진 뒤 풀로 돌아가는 플로터
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("클릭 종류별 모양")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나오기")]
    [SerializeField] private float _popStartScaleRatio = 0.3f;
    [SerializeField] private float _popDuration = 0.2f;

    [Header("떠오르기")]
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _riseDuration = 0.8f;

    [Header("흐려지기")]
    [SerializeField] private float _fadeStartTime = 0.4f;
    [SerializeField] private float _fadeDuration = 0.4f;

    private Sequence _sequence;

    public void Show(ClickInfo clickInfo, Action<DamageFloater> onFinished)
    {
        // 글자 칸이 비어 있으면 오류로 알린다
        if (_damageText == null)
        {
            Debug.LogError("DamageFloater: DamageText 칸이 비어 있습니다.", this);
            return;
        }

        // 클릭 종류에 맞는 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 맞은 자리에 대미지 글자를 적는다
        transform.position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, transform.position.z);
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;
        transform.localScale = Vector3.one * (targetScale * _popStartScaleRatio);

        // 이전 연출을 끊고 튀어나오기, 떠오르기, 흐려지기를 한 Sequence로 묶는다
        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(transform.position.y + _riseDistance, _riseDuration));
        _sequence.Insert(_fadeStartTime, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, _fadeDuration));

        // 연출이 끝나면 꺼내 간 쪽에 알려 풀로 돌려보낸다
        _sequence.OnComplete(() => onFinished?.Invoke(this));
    }

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 연출을 끊는다
        _sequence?.Kill();
    }
}
