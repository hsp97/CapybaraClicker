using System;
using Cysharp.Threading.Tasks;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using UnityEngine;

// Supabase Auth로 가입과 로그인, 로그아웃을 처리하는 인증 서비스
public class SupabaseAuthService : IAuthService
{
    private readonly SupabaseConnect _connect;

    public SupabaseAuthService(SupabaseConnect connect)
    {
        _connect = connect;
    }

    public async UniTask<AuthResult> Login(Account account)
    {
        try
        {
            await _connect.InitializeAsync();
            Session session = await _connect.Client.Auth.SignIn(account.Email, account.Password);

            return ToResult(session);
        }
        catch (GotrueException e) when (e.Reason == FailureHint.Reason.UserBadLogin)
        {
            // Supabase는 없는 계정과 틀린 비밀번호를 구분해 주지 않는다 (둘 다 UserBadLogin)
            return new AuthResult(false, AuthFailReason.AccountNotFound);
        }
        catch (Exception e)
        {
            // 연결 불가, 시간 초과 같은 그 밖의 실패는 연결 문제로 본다
            Debug.LogWarning($"로그인 요청 실패: {e.Message}");
            return new AuthResult(false, AuthFailReason.DisabledConnection);
        }
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        try
        {
            await _connect.InitializeAsync();
            Session session = await _connect.Client.Auth.SignUp(account.Email, account.Password);

            return ToResult(session);
        }
        catch (GotrueException e) when (e.Reason == FailureHint.Reason.UserAlreadyRegistered)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }
        catch (GotrueException e) when (e.Reason == FailureHint.Reason.UserBadPassword)
        {
            // 비밀번호가 너무 짧은 경우 등
            return new AuthResult(false, AuthFailReason.WrongPassword);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"가입 요청 실패: {e.Message}");
            return new AuthResult(false, AuthFailReason.DisabledConnection);
        }
    }

    public async UniTask<bool> Logout()
    {
        try
        {
            await _connect.Client.Auth.SignOut();
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"로그아웃 요청 실패: {e.Message}");
            return false;
        }
    }

    // 세션이 있으면 성공, 없으면(이메일 인증 대기 등) 실패로 바꾼다
    private static AuthResult ToResult(Session session)
    {
        if (session?.User == null)
        {
            return new AuthResult(false, AuthFailReason.DisabledConnection);
        }

        return new AuthResult(true, default, session.User.Email, session.AccessToken);
    }
}
