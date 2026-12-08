using System;

// 이번 바퀴에서 받은 칸 수와 마지막 수령 날짜를 들고, 오늘 날짜를 받아 수령 규칙을 판정하는 엔티티
public class Attendance : IReadOnlyAttendance
{
    // 이번 바퀴에서 받은 칸 수 (처음 0)
    public int ClaimedCount { get; private set; }

    // 마지막으로 받은 날짜 (처음 null)
    public DateTime? LastClaimDate { get; private set; }

    // 받은 적 없는 처음 상태를 만든다
    public Attendance()
    {
        // 필드의 기본값(0, null)이 처음 상태이므로 따로 할 일이 없다
    }

    // 받은 적이 없거나 LastClaimDate < today이면 true
    public bool CanClaim(DateTime today)
    {
        // 받은 적이 없으면 받을 수 있다
        if (!LastClaimDate.HasValue)
        {
            return true;
        }

        // 마지막 수령 날짜가 오늘보다 앞서야 받을 수 있다
        return LastClaimDate.Value.Date < today.Date;
    }

    // 오늘 받을(또는 오늘 받은) 일차 1~7을 돌려준다
    public int GetTodayDay(DateTime today)
    {
        // 오늘 받을 수 있으면 다음 칸이 오늘 일차다
        if (CanClaim(today))
        {
            return ClaimedCount + 1;
        }

        // 오늘 이미 받았으면 받은 칸이 오늘 일차다
        return ClaimedCount;
    }

    // day일차 칸의 상태를 돌려준다
    public AttendanceSlotState GetSlotState(int day, DateTime today)
    {
        // 일차가 1~7 안인지 확인한다
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{AttendanceRewardTableSO.DayCount} 사이여야 합니다.");
        }

        // 이미 받은 칸이면 Claimed다
        if (day <= ClaimedCount)
        {
            return AttendanceSlotState.Claimed;
        }

        // 오늘 받을 수 있는 칸이면 Ready, 그 밖에는 Locked다
        if (CanClaim(today) && day == GetTodayDay(today))
        {
            return AttendanceSlotState.Ready;
        }

        return AttendanceSlotState.Locked;
    }

    // 받을 수 없으면 false, 받으면 칸 수를 올리고 LastClaimDate = today의 날짜
    public bool TryClaim(DateTime today)
    {
        // 받을 수 없으면 상태를 바꾸지 않고 false를 돌려준다
        if (!CanClaim(today))
        {
            return false;
        }

        // 칸 수를 올리고 마지막 수령 날짜를 오늘의 날짜로 적는다
        ClaimedCount++;
        LastClaimDate = today.Date;
        return true;
    }
}
