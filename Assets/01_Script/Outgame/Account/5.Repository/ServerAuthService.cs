using Cysharp.Threading.Tasks;
using UnityEngine;

[System.Serializable]
public class EmailData
{
    public string email;
}

public class ServerAuthService : IAuthService
{
    // 로그인한 이메일 (로그아웃 요청에 쓴다)
    private string _email;

    public async UniTask<AuthResult> Login(Account account)
    {
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);

        int reTry = 0;
        while (reTry < 3)
        {
            ServerResponse response = await ServerApi.PostAsync("/auth/login", data);

            if (response.StatusCode == 401)
            {
                return new AuthResult(false, AuthFailReason.AccountNotFound);
            }

            if (response.IsSuccess)
            {
                EmailData loginData = JsonUtility.FromJson<EmailData>(response.Body);

                // 서버 응답의 email 값이 유효하면 로그아웃에 쓰려고 저장
                if (loginData != null && !string.IsNullOrEmpty(loginData.email))
                {
                    _email = loginData.email;

                    Debug.Log($"로그인 성공: {loginData.email}");
                }

                LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);
                return new AuthResult(true, default, loginResponse.email, loginResponse.access_token);
            }
            reTry++;
            Debug.Log($"재시도{reTry}");
        }

        return new AuthResult(false, AuthFailReason.DisabledConnection);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/register", data);

        if (!response.IsSuccess)
        {
            // 그 밖의 실패(연결 불가, 서버 오류)는 연결 문제로 본다
            return new AuthResult(false, AuthFailReason.DisabledConnection);
        }

        // 서버가 400으로 거절하면 이미 가입된 이메일이다
        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);
        return new AuthResult(true, default, loginResponse.email, loginResponse.access_token);
    }

    public async UniTask<bool> Logout()
    {
        EmailData dataObj = new EmailData { email = _email };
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
        // 저장해둔 이메일이 있으면 로그인 상태, 없으면 로그아웃 상태
        if (!string.IsNullOrEmpty(_email))
        {
            Debug.Log($"저장된 이메일: {_email}");
        }
        else
        {
            Debug.Log("저장된 이메일이 없습니다. (로그아웃 상태)");
        }
    }
}
