using _01_Script.Network;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class AccountManager : SingletonBehaviour<AccountManager>
{
    private IAuthService _authService;

    // 인증과 플레이어 데이터 저장소가 함께 쓰는 Supabase 연결
    public SupabaseConnect Connect { get; private set; }

    public string Email { get; private set; }
    public string AccessToken { get; private set; }
    public bool IsLogin => Email != null;

    protected override void Awake()
    {
        base.Awake();

        DontDestroyOnLoad(gameObject);

        // _authService = new LocalAuthService();
        // _authService = new ServerAuthService();
        Connect = new SupabaseConnect();
        _authService = new SupabaseAuthService(Connect);
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 인증 서비스에 로그인을 맡긴다.
        AuthResult result = await _authService.Login(account);

        // 성공하면 그 계정의 이메일을 들고 있는다.
        if (result.IsSuccess)
        {
            Email = account.Email;
            AccessToken = result.AccessToken;
        }

        // 결과를 그대로 돌려준다.
        return result;
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 인증 서비스에 가입을 맡긴다.
        AuthResult result = await _authService.Register(account);

        // 성공하면 그 계정의 이메일을 들고 있는다.
        if (result.IsSuccess)
        {
            Email = account.Email;
            AccessToken = result.AccessToken;
        }

        // 결과를 그대로 돌려준다.
        return result;
    }

    public async void LogOut()
    {
        // 인증 서비스에 로그아웃을 맡긴다.
        await _authService.Logout();

        // 들고 있던 이메일을 비운다.
        Email = null;
    }
}