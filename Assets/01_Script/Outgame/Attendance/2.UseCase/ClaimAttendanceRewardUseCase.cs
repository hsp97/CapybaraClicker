// 출석 기록을 먼저 바꾸고, 성공했을 때만 보상 재화를 지급하는 유스케이스 (싱글톤을 바로 불러 Play로 확인한다)
public class ClaimAttendanceRewardUseCase
{
    // 오늘 받을 수 있는지 돌려준다
    public bool CanExecute()
    {
        // 매니저가 오늘 받을 수 있다고 하는지 돌려준다
        return AttendanceManager.Instance.CanClaimToday;
    }

    // CanExecute 재확인 후 출석 기록을 바꾸고, 성공했을 때만 보상을 지급한다
    public bool Execute()
    {
        // 받을 수 없으면 아무것도 하지 않는다
        if (!CanExecute())
        {
            return false;
        }

        // 기록을 바꾸기 전에 오늘 일차의 보상을 읽어 둔다
        Currency reward = AttendanceManager.Instance.GetReward(AttendanceManager.Instance.TodayDay);

        // 출석 기록을 먼저 바꾸고, 실패하면 재화를 늘리지 않는다
        if (!AttendanceManager.Instance.TryClaim())
        {
            return false;
        }

        // 성공했을 때만 보상을 지급한다
        CurrencyManager.Instance.AddCurrency(reward);
        return true;
    }
}
