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

    // lastDate까지 하루도 거르지 않고 count칸을 받은 출석을 만든다.
    private static Attendance CreateAttendanceClaimedUntil(int count, DateTime lastDate)
    {
        // 준비: 처음 상태를 만들고 count일 전부터 lastDate까지 매일 받는다.
        Attendance attendance = new Attendance();
        for (int i = count - 1; i >= 0; i--)
        {
            attendance.TryClaim(lastDate.AddDays(-i));
        }

        return attendance;
    }

    // 1~7일차 칸 상태를 모두 읽어 배열로 돌려준다.
    private static AttendanceSlotState[] GetAllSlotStates(Attendance attendance, DateTime today)
    {
        // 실행: 1~7일차 칸 상태를 차례로 읽는다.
        AttendanceSlotState[] states = new AttendanceSlotState[7];
        for (int day = 1; day <= 7; day++)
        {
            states[day - 1] = attendance.GetSlotState(day, today);
        }

        return states;
    }

    [Test]
    public void GetTodayDay_D에_1칸째를_받은_상태에서_D_더하기_1에_부르면_2다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: D+1의 일차를 묻는다.
        int day = attendance.GetTodayDay(D.AddDays(1));

        // 확인: 2여야 한다.
        Assert.That(day, Is.EqualTo(2));
    }

    [Test]
    public void CanClaim_D에_1칸째를_받은_상태에서_D_더하기_1에_부르면_true다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateClaimedAttendance();

        // 실행: D+1에 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(D.AddDays(1));

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetTodayDay_D에_2칸째를_받은_상태에서_D_더하기_3에_부르면_1로_돌아가지_않고_3이다()
    {
        // 준비: D에 2칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(2, D);

        // 실행: D+3의 일차를 묻는다.
        int day = attendance.GetTodayDay(D.AddDays(3));

        // 확인: 3이어야 한다.
        Assert.That(day, Is.EqualTo(3));
    }

    [Test]
    public void GetSlotState_D_빼기_1에_2칸째를_받은_상태에서_D에_1과_2일차를_부르면_모두_Claimed다()
    {
        // 준비: D-1에 2칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(2, D.AddDays(-1));

        // 실행: D에 1·2일차 칸 상태를 묻는다.
        AttendanceSlotState[] states = { attendance.GetSlotState(1, D), attendance.GetSlotState(2, D) };

        // 확인: 모두 Claimed여야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void GetSlotState_D_빼기_1에_2칸째를_받은_상태에서_D에_3일차를_부르면_Ready다()
    {
        // 준비: D-1에 2칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(2, D.AddDays(-1));

        // 실행: D에 3일차 칸 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(3, D);

        // 확인: Ready여야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void GetSlotState_D_빼기_1에_2칸째를_받은_상태에서_D에_4에서_7일차를_부르면_모두_Locked다()
    {
        // 준비: D-1에 2칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(2, D.AddDays(-1));

        // 실행: D에 4~7일차 칸 상태를 묻는다.
        AttendanceSlotState[] states = new AttendanceSlotState[4];
        for (int day = 4; day <= 7; day++)
        {
            states[day - 4] = attendance.GetSlotState(day, D);
        }

        // 확인: 모두 Locked여야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void GetSlotState_D에_2칸째를_받은_상태에서_D에_3일차를_부르면_Locked다()
    {
        // 준비: D에 2칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(2, D);

        // 실행: D에 3일차 칸 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(3, D);

        // 확인: Locked여야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void TryClaim_D_빼기_1에_6칸째를_받은_상태에서_D에_부르면_ClaimedCount가_7이다()
    {
        // 준비: D-1에 6칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(6, D.AddDays(-1));

        // 실행: D에 받는다.
        attendance.TryClaim(D);

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void GetSlotState_D에_7칸째를_받은_상태에서_D에_1에서_7일차를_부르면_모두_Claimed다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D에 1~7일차 칸 상태를 묻는다.
        AttendanceSlotState[] states = GetAllSlotStates(attendance, D);

        // 확인: 모두 Claimed여야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void CanClaim_D에_7칸째를_받은_상태에서_D에_부르면_false다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D에 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(D);

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetTodayDay_D에_7칸째를_받은_상태에서_D에_부르면_7이다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D의 일차를 묻는다.
        int day = attendance.GetTodayDay(D);

        // 확인: 7이어야 한다.
        Assert.That(day, Is.EqualTo(7));
    }

    [Test]
    public void CanClaim_D에_7칸째를_받은_상태에서_D_더하기_1에_부르면_true다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D+1에 받을 수 있는지 묻는다.
        bool result = attendance.CanClaim(D.AddDays(1));

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetTodayDay_D에_7칸째를_받은_상태에서_D_더하기_1에_부르면_1이다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D+1의 일차를 묻는다.
        int day = attendance.GetTodayDay(D.AddDays(1));

        // 확인: 1이어야 한다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void GetSlotState_D에_7칸째를_받은_상태에서_D_더하기_1에_1일차를_부르면_Ready다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D+1에 1일차 칸 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(1, D.AddDays(1));

        // 확인: Ready여야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void GetSlotState_D에_7칸째를_받은_상태에서_D_더하기_1에_2에서_7일차를_부르면_모두_Locked다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D+1에 2~7일차 칸 상태를 묻는다.
        AttendanceSlotState[] states = new AttendanceSlotState[6];
        for (int day = 2; day <= 7; day++)
        {
            states[day - 2] = attendance.GetSlotState(day, D.AddDays(1));
        }

        // 확인: 모두 Locked여야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void TryClaim_D에_7칸째를_받은_상태에서_D_더하기_1에_부르면_true를_돌려준다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D+1에 받는다.
        bool result = attendance.TryClaim(D.AddDays(1));

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void TryClaim_D에_7칸째를_받은_상태에서_D_더하기_1에_받으면_ClaimedCount가_1이다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D+1에 받는다.
        attendance.TryClaim(D.AddDays(1));

        // 확인: 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim_D에_7칸째를_받은_상태에서_D_더하기_1에_받으면_LastClaimDate가_D_더하기_1이다()
    {
        // 준비: D에 7칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(7, D);

        // 실행: D+1에 받는다.
        attendance.TryClaim(D.AddDays(1));

        // 확인: 마지막 수령 날짜가 D+1이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(D.AddDays(1)));
    }

    [Test]
    public void 값_생성자_3칸_날짜_D로_만들면_ClaimedCount가_3이다()
    {
        // 준비와 실행: 3칸, 날짜 D로 만든다.
        Attendance attendance = new Attendance(3, D);

        // 확인: 받은 칸 수가 3이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 값_생성자_3칸_날짜_D로_만들면_LastClaimDate가_D다()
    {
        // 준비와 실행: 3칸, 날짜 D로 만든다.
        Attendance attendance = new Attendance(3, D);

        // 확인: 마지막 수령 날짜가 D여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(D));
    }

    [Test]
    public void 값_생성자_0칸_날짜_null로_만들면_예외_없이_ClaimedCount가_0이다()
    {
        // 준비와 실행: 0칸, 날짜 null로 만든다.
        Attendance attendance = null;
        Assert.That(() => attendance = new Attendance(0, null), Throws.Nothing);

        // 확인: 받은 칸 수가 0이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 값_생성자_7칸_날짜_D로_만들면_예외_없이_ClaimedCount가_7이다()
    {
        // 준비와 실행: 7칸, 날짜 D로 만든다.
        Attendance attendance = null;
        Assert.That(() => attendance = new Attendance(7, D), Throws.Nothing);

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 값_생성자_날짜에_시각이_붙어_있으면_LastClaimDate는_날짜만_담은_D다()
    {
        // 준비와 실행: D 12시 날짜로 만든다.
        Attendance attendance = new Attendance(3, D.AddHours(12));

        // 확인: 마지막 수령 날짜가 시각 없는 D여야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(D));
    }

    [Test]
    public void 값_생성자_받은_칸이_음수_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행, 확인: -1칸으로 만들면 범위 밖 예외여야 한다.
        Assert.That(() => new Attendance(-1, D), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void 값_생성자_받은_칸이_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행, 확인: 8칸으로 만들면 범위 밖 예외여야 한다.
        Assert.That(() => new Attendance(8, D), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void 값_생성자_받은_칸이_3인데_날짜가_null이면_ArgumentException을_던진다()
    {
        // 준비와 실행, 확인: 3칸에 날짜 null이면 ArgumentException이어야 한다.
        Assert.That(() => new Attendance(3, null), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 값_생성자_받은_칸이_0인데_날짜가_D이면_ArgumentException을_던진다()
    {
        // 준비와 실행, 확인: 0칸에 날짜 D이면 ArgumentException이어야 한다.
        Assert.That(() => new Attendance(0, D), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void CanClaim_D에_받은_상태에서_D_빼기_1에_부르면_false다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(1, D);

        // 실행: 시계를 하루 되돌린 D-1에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(D.AddDays(-1));

        // 확인: false여야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void TryClaim_D에_받은_상태에서_D_빼기_1에_부르면_false를_돌려주고_상태가_바뀌지_않는다()
    {
        // 준비: D에 1칸째를 받은 상태를 만든다.
        Attendance attendance = CreateAttendanceClaimedUntil(1, D);

        // 실행: D-1에 받기를 시도한다.
        bool claimed = attendance.TryClaim(D.AddDays(-1));

        // 확인: false이고 받은 칸과 마지막 수령 날짜가 그대로여야 한다.
        Assert.That(claimed, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(D));
    }
}
