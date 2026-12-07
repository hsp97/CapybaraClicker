using JetBrains.Annotations;

public class AuthResult
{
    public bool IsSuccess { get; }
    [CanBeNull] public AuthFailReason FailReason { get; }

    public AuthResult(bool isSuccess, AuthFailReason failReason)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
    }

}