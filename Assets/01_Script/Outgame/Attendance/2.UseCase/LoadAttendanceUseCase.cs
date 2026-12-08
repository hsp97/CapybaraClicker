using System;

// 로그인한 계정의 이메일을 읽어 출석 기록을 불러오게 하는 유스케이스 (싱글톤을 바로 불러 Play로 확인한다)
public class LoadAttendanceUseCase
{
    // 로그인한 이메일로 출석 기록을 불러온다 (이메일이 없으면 InvalidOperationException)
    public void Execute()
    {
        // 로그인한 이메일을 읽는다
        string email = AccountManager.Instance.Email;

        // 이메일이 없으면 임시 키를 쓰지 않고 예외로 막는다
        if (string.IsNullOrEmpty(email))
        {
            throw new InvalidOperationException("로그인하지 않아 출석 기록을 불러올 수 없습니다.");
        }

        // 매니저에 이메일을 넘겨 기록을 불러오게 한다
        AttendanceManager.Instance.Load(email);
    }
}
