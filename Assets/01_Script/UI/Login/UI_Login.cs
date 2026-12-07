using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 비동기 불러오기는 0.9에서 멈췄다가 씬을 켤 때 끝나므로 0.9를 100%로 본다.
    private const float LoadedProgress = 0.9f;

    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private bool _isLoading;

    private void Start()
    {
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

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
        // 이미 게임 씬을 불러오는 중이면 무시한다.
        if (_isLoading)
        {
            return;
        }

        // 두 칸의 글자로 가입 또는 로그인을 맡긴다.
        AuthResult result = _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);

        // 실패하면 이유를 안내 글에 적는다.
        if (!result.IsSuccess)
        {
            _messageText.text = ToFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일을 안내 글과 Console에 남긴다.
        string successMessage = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = successMessage;
        Debug.Log(successMessage);

        // 이미 로그인했으므로 버튼을 다시 누르지 못하게 한다.
        _loginButton.interactable = _logInOrRegisterUseCase.CanExecute();

        // 로딩 화면을 보이며 게임 씬을 불러온다.
        StartCoroutine(LoadGameScene());
    }

    private IEnumerator LoadGameScene()
    {
        // 두 번 불러오지 않도록 불러오는 중임을 표시한다.
        _isLoading = true;

        // 로그인 화면을 끄고 로딩 화면을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 게임 씬을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 슬라이더와 글자로 보인다.
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / LoadedProgress);
            _progressSlider.value = progress;
            _progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
            yield return null;
        }
    }

    private static string ToFailMessage(AuthFailReason reason)
    {
        // 실패 이유를 한국어 안내 글로 바꾼다.
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
