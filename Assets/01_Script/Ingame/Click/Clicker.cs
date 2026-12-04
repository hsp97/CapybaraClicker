using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// 클릭을 하면 카피바라를 때리는 클리커
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 클릭 처리
        HandleClick();
    }

    // 누름이 끝난 위치에 있는 카피바라를 때린다
    private void HandleClick()
    {
        // 이번 프레임에 누름이 끝나지 않았으면 무시
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // 클릭한 스크린 좌표계를 월드 좌표계로 변경
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 그 위치의 콜라이더를 찾음
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // 카피바라면 때림
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual);
        }
    }
}
