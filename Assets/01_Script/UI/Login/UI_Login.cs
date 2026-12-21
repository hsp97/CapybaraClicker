using System;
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

    [SerializeField] private UI_RetryPopup _retryPopup;

    private readonly EmailSpecification _emailSpecification = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpecification = new PasswordSpecification();

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private bool _isLoading;

    private void Start()
    {
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 로그인 버튼 클릭을 받는다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 이메일·비밀번호를 입력할 때마다 검사한다.
        _emailInputField.onValueChanged.AddListener(OnInputChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputChanged);

        // 처음 입력값으로 안내 글과 버튼 상태를 한 번 맞춘다.
        ValidateInputs();
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 입력 칸이 남아 있으면 구독을 해제한다.
        if (_emailInputField != null)
        {
            _emailInputField.onValueChanged.RemoveListener(OnInputChanged);
        }

        if (_passwordInputField != null)
        {
            _passwordInputField.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string _)
    {
        // 어느 칸이 바뀌든 두 칸을 함께 다시 검사한다.
        ValidateInputs();
    }

    private void ValidateInputs()
    {
        string email = _emailInputField.text;
        string password = _passwordInputField.text;

        // 두 명세로 입력값을 검사한다.
        bool isEmailValid = _emailSpecification.IsSatisfiedBy(email);
        bool isPasswordValid = _passwordSpecification.IsSatisfiedBy(password);

        // 아직 비어 있는 칸은 안내하지 않고, 입력한 칸이 틀렸으면 그 이유를 보인다(이메일 먼저).
        if (!isEmailValid && email.Length > 0)
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!isPasswordValid && password.Length > 0)
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 두 칸이 모두 맞고 로그인할 수 있는 상태일 때만 버튼을 켠다.
        _loginButton.interactable = isEmailValid && isPasswordValid && !_isLoading && _logInOrRegisterUseCase.CanExecute();
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 게임 씬을 불러오는 중이면 무시한다.
        if (_isLoading)
        {
            return;
        }

        // 요청이 끝날 때까지 버튼과 입력 칸을 막는다.
        SetBusy(true);

        // 두 칸의 글자로 가입 또는 로그인을 맡긴다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);

        // 기다리는 동안 화면이 사라졌으면(Play 중지, 씬 이동) 이어서 하지 않는다.
        if (this == null)
        {
            return;
        }

        if (result.FailReason == AuthFailReason.DisabledConnection)
        {
            _retryPopup.Open("서버에 연결하지 못했어요.\n게임을 다시 시작해 주세요.");
            return;
        }

        // 실패하면 이유를 안내 글에 적고 다시 입력할 수 있게 푼다.
        if (!result.IsSuccess)
        {
            SetBusy(false);
            _messageText.text = ToFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일을 안내 글과 Console에 남긴다.
        string successMessage = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = successMessage;

        // 이미 로그인했으므로 버튼을 다시 누르지 못하게 한다.
        _loginButton.interactable = _logInOrRegisterUseCase.CanExecute();

        // 데이터를 받는 동안 멈춘 것처럼 보이지 않게 로그인 화면을 끄고 로딩 화면을 먼저 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        try
        {
            await PlayerDataManager.Instance.LoadAsync();
        }
        catch (Exception e)
        {
            // 원인을 알 수 있게 Console에 남긴다
            Debug.LogException(e);

            // Todo. 여러 문제로 데이터 불러오기에 실패한다면?
            // 1. 3번 정도 재시도를 한다.
            // 2. 그래도 실패하면 안내 팝업과 함께 게임 재시작을 유도
            // 3. 최악: 새 데이터로 덮어쓴다.

        }

        // 기다리는 동안 화면이 사라졌으면(Play 중지, 씬 이동) 게임 씬을 불러오지 않는다.
        if (this == null)
        {
            return;
        }

        // 로딩 화면을 보이며 게임 씬을 불러온다.
        StartCoroutine(LoadGameScene());
    }

    private void SetBusy(bool isBusy)
    {
        // 요청·로딩 중에는 버튼과 입력 칸을 눌러지지 않게 하고, 끝나면 입력 검사로 버튼 상태를 되돌린다.
        _isLoading = isBusy;
        _emailInputField.interactable = !isBusy;
        _passwordInputField.interactable = !isBusy;
        _loginButton.interactable = false;

        if (!isBusy)
        {
            ValidateInputs();
        }
    }

    private IEnumerator LoadGameScene()
    {
        // 두 번 불러오지 않도록 불러오는 중임을 표시한다.
        _isLoading = true;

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
