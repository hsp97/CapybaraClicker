// 계정의 가입과 로그인, 로그아웃을 맡는 인증 서비스의 약속
using Cysharp.Threading.Tasks;

public interface IAuthService
{
    // 계정으로 로그인
    UniTask<AuthResult> Login(Account account);

    // 회원가입
    UniTask<AuthResult> Register(Account account);

    UniTask<bool> Logout();
}