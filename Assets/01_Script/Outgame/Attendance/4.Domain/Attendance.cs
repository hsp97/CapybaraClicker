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

    // 저장된 값으로 만든다 (LastClaimDate는 날짜만 담는다)
    public Attendance(int claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸 수가 0~7 안인지 확인한다
        if (claimedCount < 0 || claimedCount > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0~{AttendanceRewardTableSO.DayCount} 사이여야 합니다.");
        }

        // 칸과 날짜가 짝이 맞는지 확인한다
        if (claimedCount > 0 && !lastClaimDate.HasValue)
        {
            throw new ArgumentException("받은 칸이 있으면 마지막 수령 날짜가 있어야 합니다.", nameof(lastClaimDate));
        }

        if (claimedCount == 0 && lastClaimDate.HasValue)
        {
            throw new ArgumentException("받은 칸이 없으면 마지막 수령 날짜도 없어야 합니다.", nameof(lastClaimDate));
        }

        // 칸 수를 담고 날짜는 시각을 떼고 담는다
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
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
        // 7칸을 다 받고 다음 날이 되면 새 바퀴의 1일차다
        if (CanClaim(today) && ClaimedCount == AttendanceRewardTableSO.DayCount)
        {
            return 1;
        }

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

        // 새 바퀴가 시작되면 받은 칸이 모두 비워진 것으로 본다
        bool isNewLap = ClaimedCount == AttendanceRewardTableSO.DayCount && CanClaim(today);

        // 이미 받은 칸이면 Claimed다
        if (!isNewLap && day <= ClaimedCount)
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

        // 7칸을 다 받았으면 1칸으로 돌아가고, 아니면 칸 수를 올린다
        ClaimedCount = ClaimedCount == AttendanceRewardTableSO.DayCount ? 1 : ClaimedCount + 1;

        // 마지막 수령 날짜를 오늘의 날짜로 적는다
        LastClaimDate = today.Date;
        return true;
    }
}
