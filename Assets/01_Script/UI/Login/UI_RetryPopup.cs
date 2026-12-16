using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인에 여러 번 실패했을 때 안내 메시지와 재시작 버튼을 보이는 팝업 UI 클래스.
public class UI_RetryPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _restartButton;

    // 안내 메시지를 적고 창을 켠다.
    public void Open(string message)
    {
        // 메시지를 먼저 적는다.
        _messageText.text = message;

        // 창 오브젝트를 켠다 (처음 켜질 때 Start가 돈다).
        gameObject.SetActive(true);
    }

    private void Start()
    {
        // 재시작 버튼 클릭을 받는다.
        _restartButton.onClick.AddListener(OnRestartButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveListener(OnRestartButtonClicked);
        }
    }

    private void OnRestartButtonClicked()
    {
        // 지금 열려 있는 씬을 처음부터 다시 불러온다.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
