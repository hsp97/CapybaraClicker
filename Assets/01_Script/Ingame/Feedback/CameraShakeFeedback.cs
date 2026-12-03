using DG.Tweening;
using UnityEngine;

// 카피바라를 수동 클릭하면 메인 카메라를 흔드는 피드백
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("카메라 흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.1f;
    [SerializeField] private float _shakeStrength = 0.1f;
    [SerializeField] private int _shakeVibrato = 15;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 메인 카메라를 한 번 찾고, 없으면 오류로 알린다
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("CameraShakeFeedback: MainCamera 태그가 붙은 카메라를 찾지 못했습니다.", this);
            return;
        }

        // 흔든 뒤 돌아갈 기준 위치를 기억한다
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo info)
    {
        // 수동 클릭일 때만 흔든다
        if (info.ClickType != ClickType.Manual)
        {
            return;
        }

        // 카메라가 없으면 오류로 알린다
        if (_cameraTransform == null)
        {
            Debug.LogError("CameraShakeFeedback: 흔들 카메라가 없습니다.", this);
            return;
        }

        // 이전 흔들기를 끊고 기준 위치로 되돌린다
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 카메라를 흔든다
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness);
    }
}
