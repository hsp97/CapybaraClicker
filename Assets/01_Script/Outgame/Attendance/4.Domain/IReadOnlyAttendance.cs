using System;

// 출석 상태와 규칙 판정을 읽기만 하는 약속 (받기는 AttendanceManager.TryClaim으로만 한다)
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }
    bool CanClaim(DateTime today);
    int GetTodayDay(DateTime today);
    AttendanceSlotState GetSlotState(int day, DateTime today);
}
