using System.Net.Http;
using System.Net.Http.Headers;
using Cysharp.Threading.Tasks;
using UnityEngine;

[System.Serializable]
public class EmailData
{
    public string email;
}

public class ServerAuthService : IAuthService
{
    private readonly HttpClient _http;

    public async UniTask<AuthResult> Login(Account account)
    {
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", data);
        Debug.Log(response.Body);

        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.AccountNotFound);
        }

        if (response.IsSuccess)
        {
            EmailData loginData = JsonUtility.FromJson<EmailData>(response.Body);

            // 서버 응답의 result가 true이고 email 값이 유효할 때 헤더에 저장
            if (loginData != null && !string.IsNullOrEmpty(loginData.email))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginData.email);

                Debug.Log($"로그인 성공 및 헤더 저장 완료: {loginData.email}");
            }

            return new AuthResult(true, default);
        }
        else
        {
            return new AuthResult(false, default);
        }

        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", response.Body);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/register", data);

        if (response.IsSuccess)
        {
            return new AuthResult(true, default);
        }
        else
        {
            return new AuthResult(false, default);
        }
    }

    public async UniTask<bool> Logout()
    {
        string email = _http.DefaultRequestHeaders.Authorization.Parameter;
        EmailData dataObj = new EmailData { email = email };
        string data = JsonUtility.ToJson(dataObj);

        ServerResponse response = await ServerApi.PostAsync("/auth/logout", data);

        if (response.IsSuccess)
        {
            Debug.Log("로그아웃 성공");
            return true;
        }

        return false;
    }

    public void CheckLogout()
    {
        // 1. 헤더가 설정되어 있는지(로그인 상태인지) 확인
        if (_http.DefaultRequestHeaders.Authorization != null)
        {
            // "Bearer" 출력
            string scheme = _http.DefaultRequestHeaders.Authorization.Scheme;

            // 저장해둔 이메일(또는 토큰) 값 출력
            string email = _http.DefaultRequestHeaders.Authorization.Parameter;

            Debug.Log($"인증 방식: {scheme}, 저장된 값: {email}");

            // 전체 문자열 형태("Bearer user@example.com")로 보고 싶을 때
            Debug.Log($"전체 헤더: {_http.DefaultRequestHeaders.Authorization.ToString()}");
        }
        else
        {
            Debug.Log("현재 Authorization 헤더가 비어있습니다. (로그아웃 상태)");
        }
    }
}