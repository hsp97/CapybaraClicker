// 출석 엔티티가 오늘 받기 규칙과 칸 상태 판정을 지키는지 확인하는 테스트.

using System;
using NUnit.Framework;

public class AttendanceTests
{
    private static readonly DateTime D = new DateTime(2026, 1, 1);

    // D에 1칸째를 받은 출석을 만든다.
    private static Attendance CreateClaimedAttendance()
    {
        // 준비: 처음 상태를 만들고 D에 받는다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(D);
        return attendance;
    }

    [Test]
    public void 새로_만든_처음_상태이면_ClaimedCount는_0이다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 받은 칸 수를 읽는다.
        int count = attendance.ClaimedCount;

        // 확인: 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void 새로_만든_처음_상태이면_LastClaimDate는_null이다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 마지막 수령 날짜를 읽는다.
        DateTime? last = attendance.LastClaimDate;

        // 확인: null이어야 한다.
        Assert.That(last, Is.Null);
    }

    [Test]
    public void CanClaim_받은_적이_없는_상태에서_D에_부르면_true다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: D에 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(D);

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetTodayDay_받은_적이_없는_상태에서_D에_부르면_1이다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: D의 일차를 묻는다.
        int day = attendance.GetTodayDay(D);

        // 확인: 1이어야 한다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim_받은_적이_없는_상태에서_D에_부르면_true를_돌려준다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: D에 받는다.
        bool result = attendance.TryClaim(D);

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void TryClaim_받은_적이_없는_상태에서_D에_받으면_ClaimedCount가_1이다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: D에 받는다.
        attendance.TryClaim(D);

        // 확인: 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim_받은_적이_없는_상태에서_D에_받으면_LastClaimDate가_D다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: D에 받는다.
        attendance.TryClaim(D);

        // 확인: 마지막 수령 날짜가 D여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(D));
    }

    [Test]
    public void TryClaim_D에_이미_받은_상태에서_D에_다시_부르면_false를_돌려준다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: D에 다시 받는다.
        bool result = attendance.TryClaim(D);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void TryClaim_D에_이미_받은_상태에서_D에_다시_부르면_ClaimedCount가_1_그대로다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: D에 다시 받는다.
        attendance.TryClaim(D);

        // 확인: 받은 칸 수가 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim_D에_이미_받은_상태에서_D에_다시_부르면_LastClaimDate가_D_그대로다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: D에 다시 받는다.
        attendance.TryClaim(D);

        // 확인: 마지막 수령 날짜가 D 그대로여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(D));
    }

    [Test]
    public void CanClaim_D에_이미_받은_상태에서_D에_부르면_false다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: D에 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(D);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetTodayDay_D에_1칸째를_받은_상태에서_D에_부르면_1이다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: D의 일차를 묻는다.
        int day = attendance.GetTodayDay(D);

        // 확인: 1이어야 한다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void GetSlotState_받은_적이_없는_상태에서_D에_1일차를_부르면_Ready다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 1일차 칸 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(1, D);

        // 확인: Ready여야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void GetSlotState_받은_적이_없는_상태에서_D에_2에서_7일차를_부르면_모두_Locked다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 2~7일차 칸 상태를 묻는다.
        AttendanceSlotState[] states = new AttendanceSlotState[6];
        for (int day = 2; day <= 7; day++)
        {
            states[day - 2] = attendance.GetSlotState(day, D);
        }

        // 확인: 모두 Locked여야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void GetSlotState_D에_1칸째를_받은_상태에서_D에_1일차를_부르면_Claimed다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: 1일차 칸 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(1, D);

        // 확인: Claimed여야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void GetSlotState_D에_1칸째를_받은_상태에서_D에_2에서_7일차를_부르면_모두_Locked다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: 2~7일차 칸 상태를 묻는다.
        AttendanceSlotState[] states = new AttendanceSlotState[6];
        for (int day = 2; day <= 7; day++)
        {
            states[day - 2] = attendance.GetSlotState(day, D);
        }

        // 확인: 모두 Locked여야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void GetSlotState_day가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행과 확인: 0일차를 물으면 범위 밖 예외여야 한다.
        Assert.That(() => attendance.GetSlotState(0, D), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void GetSlotState_day가_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행과 확인: 8일차를 물으면 범위 밖 예외여야 한다.
        Assert.That(() => attendance.GetSlotState(8, D), Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
