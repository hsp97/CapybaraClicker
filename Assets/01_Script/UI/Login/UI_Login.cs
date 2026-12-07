using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 버튼 클릭을 받는다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }
    }

    private void OnLoginButtonClicked()
    {
        // 로그인은 다음에 연결한다.
    }
}
