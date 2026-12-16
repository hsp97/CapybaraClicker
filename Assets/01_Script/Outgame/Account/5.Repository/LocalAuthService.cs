using System;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 가입한 계정을 PlayerPrefs에 저장하고, 그 정보로 로그인과 로그아웃을 처리하는 기기 안 인증 서비스
public class LocalAuthService : IAuthService
{
    private const string KeyPrefix = "Account_";

    // 지금 로그인한 계정의 이메일, 로그인하지 않았으면 null이다
    private string _loggedInEmail;

    // 가입한 계정이면 비밀번호를 확인해 로그인한다
    public UniTask<AuthResult> Login(Account account)
    {
        string key = KeyPrefix + account.Email;

        // 가입한 적 없는 이메일이면 거절한다
        if (!PlayerPrefs.HasKey(key))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.AccountNotFound));
        }

        // 저장된 비밀번호 해시와 다르면 거절한다
        if (PlayerPrefs.GetString(key) != HashPassword(account.Password))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.WrongPassword));
        }

        // 로그인한 계정을 기억한다
        _loggedInEmail = account.Email;

        // 성공에는 실패 이유가 없지만 AuthResult 생성자가 요구하므로 기본값을 넘긴다
        return UniTask.FromResult(new AuthResult(true, default));
    }

    // 처음 보는 이메일이면 계정을 저장해 가입시킨다
    public UniTask<AuthResult> Register(Account account)
    {
        string key = KeyPrefix + account.Email;

        // 이미 가입한 이메일이면 거절한다
        if (PlayerPrefs.HasKey(key))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.EmailAlreadyExists));
        }

        // 비밀번호는 그대로 두지 않고 해시로 바꿔 저장한다
        PlayerPrefs.SetString(key, HashPassword(account.Password));

        // 가입은 드물게 일어나므로 바로 디스크에 쓴다
        PlayerPrefs.Save();

        // 성공에는 실패 이유가 없지만 AuthResult 생성자가 요구하므로 기본값을 넘긴다
        return UniTask.FromResult(new AuthResult(true, default));
    }

    public UniTask<bool> Logout()
    {
        throw new NotImplementedException();
    }

    private static string HashPassword(string password)
    {
        // 비밀번호를 SHA-256으로 해시해 16진수 문자열로 돌려준다
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(hash).Replace("-", string.Empty);
        }
    }
}
