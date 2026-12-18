using JetBrains.Annotations;

public class AuthResult
{
    public bool IsSuccess { get; }
    [CanBeNull] public AuthFailReason FailReason { get; }
    public string Email { get; }
    public string AccessToken { get; }

    public AuthResult(bool isSuccess, AuthFailReason failReason, string email = null, string accessToken = null)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        Email = email;
        AccessToken = accessToken;
    }

}