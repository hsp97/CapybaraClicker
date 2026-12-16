using System;
using Cysharp.Threading.Tasks;

// 이미 가입한 이메일이면 로그인시키고, 처음 보는 이메일이면 가입시키는 유스케이스
public class LogInOrRegisterUseCase
{
    // 아직 로그인하지 않았을 때만 실행할 수 있다
    public bool CanExecute()
    {
        return !AccountManager.Instance.IsLogin;
    }

    // 이메일과 비밀번호로 로그인을 시도하고, 가입되지 않은 계정이면 가입한다
    public async UniTask<AuthResult> Execute(string email, string password)
    {
        // 실행할 수 없는 상태면 막는다
        if (!CanExecute())
        {
            throw new InvalidOperationException("이미 로그인한 상태입니다.");
        }

        // 입력한 글자로 계정을 만든다
        Account account = new Account(email, password);

        // 먼저 로그인을 시도한다
        AuthResult result = await AccountManager.Instance.LogIn(account);

        // 가입되지 않은 계정이면 가입으로 바꿔 시도한다
        if (!result.IsSuccess && result.FailReason == AuthFailReason.AccountNotFound)
        {
            result = await AccountManager.Instance.Register(account);
        }

        return result;
    }
}
