// 출석 저장소가 계정별로 저장하고 깨진 값을 처음 상태로 바로잡는지 확인하는 테스트.

using System;
using NUnit.Framework;
using UnityEngine;

public class PlayerPrefsAttendanceRepositoryTests
{
    private const string EmailA = "tdd_attendance_a@example.com";
    private const string EmailB = "tdd_attendance_b@example.com";
    private static readonly DateTime D = new DateTime(2026, 1, 1);

    [SetUp]
    public void SetUp()
    {
        // 준비: 테스트용 키가 남아 있지 않게 지운다.
        DeleteTestKeys();
    }

    [TearDown]
    public void TearDown()
    {
        // 정리: 테스트용 키를 지운다.
        DeleteTestKeys();
    }

    // 테스트용 이메일 두 개의 키를 지운다.
    private static void DeleteTestKeys()
    {
        // 정리: 이메일마다 칸 수 키와 날짜 키를 지운다.
        foreach (string email in new[] { EmailA, EmailB })
        {
            PlayerPrefs.DeleteKey(CountKey(email));
            PlayerPrefs.DeleteKey(DateKey(email));
        }
    }

    private static string CountKey(string email)
    {
        return $"Attendance_{email}_ClaimedCount";
    }

    private static string DateKey(string email)
    {
        return $"Attendance_{email}_LastClaimDate";
    }

    // 이메일 A 자리에 칸 수와 날짜 글자를 직접 적어 둔다.
    private static void WriteRaw(int count, string date)
    {
        // 준비: 저장소를 거치지 않고 PlayerPrefs에 바로 적는다.
        PlayerPrefs.SetInt(CountKey(EmailA), count);
        PlayerPrefs.SetString(DateKey(EmailA), date);
    }

    // 이메일 A로 불러온 값이 처음 상태(0칸, 날짜 없음)인지 확인용 값으로 돌려준다.
    private static Attendance LoadA()
    {
        // 실행: 이메일 A 저장소로 불러온다.
        return new PlayerPrefsAttendanceRepository(EmailA).Load();
    }

    [Test]
    public void 생성자_이메일이_null이면_ArgumentException을_던진다()
    {
        // 실행과 확인: null 이메일로 만들면 ArgumentException이어야 한다.
        Assert.That(() => new PlayerPrefsAttendanceRepository(null), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void 생성자_이메일이_빈_문자열이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 빈 이메일로 만들면 ArgumentException이어야 한다.
        Assert.That(() => new PlayerPrefsAttendanceRepository(""), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void Load_3칸_날짜_D인_출석을_이메일_A로_저장하고_불러오면_ClaimedCount가_3이다()
    {
        // 준비: 3칸, 날짜 D인 출석을 A로 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(3, D));

        // 실행: A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 받은 칸 수가 3이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void Load_3칸_날짜_D인_출석을_이메일_A로_저장하고_불러오면_LastClaimDate가_D다()
    {
        // 준비: 3칸, 날짜 D인 출석을 A로 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(3, D));

        // 실행: A로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailA).Load();

        // 확인: 마지막 수령 날짜가 D여야 한다.
        Assert.That(loaded.LastClaimDate, Is.EqualTo(D));
    }

    [Test]
    public void Load_처음_상태를_저장하고_불러오면_처음_상태다()
    {
        // 준비: 처음 상태를 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance());

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }

    [Test]
    public void Load_7칸_날짜_D인_출석을_저장하고_불러오면_ClaimedCount가_7이다()
    {
        // 준비: 7칸, 날짜 D인 출석을 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(7, D));

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void Load_같은_이메일로_1칸을_저장한_뒤_2칸을_저장하고_불러오면_ClaimedCount가_2다()
    {
        // 준비: 같은 이메일로 1칸, 2칸을 차례로 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(1, D));
        repository.Save(new Attendance(2, D.AddDays(1)));

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 받은 칸 수가 2여야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void Save_이메일_A로_3칸을_저장하면_ClaimedCount_키에_3이_들어_있다()
    {
        // 준비: A 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 3칸을 저장한다.
        repository.Save(new Attendance(3, D));

        // 확인: 칸 수 키에 3이 들어 있어야 한다.
        Assert.That(PlayerPrefs.GetInt(CountKey(EmailA), -1), Is.EqualTo(3));
    }

    [Test]
    public void Save_이메일_A로_날짜_D를_저장하면_LastClaimDate_키에_yyyy_MM_dd_문자열이_들어_있다()
    {
        // 준비: A 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 날짜 D를 저장한다.
        repository.Save(new Attendance(3, D));

        // 확인: 날짜 키에 "2026-01-01"이 들어 있어야 한다.
        Assert.That(PlayerPrefs.GetString(DateKey(EmailA), "없음"), Is.EqualTo("2026-01-01"));
    }

    [Test]
    public void Load_이메일_A로만_저장하고_이메일_B로_불러오면_처음_상태다()
    {
        // 준비: A로만 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, D));

        // 실행: B로 불러온다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }

    [Test]
    public void Load_아무것도_저장하지_않은_이메일로_불러오면_예외_없이_처음_상태다()
    {
        // 실행: 저장 없이 불러온다.
        Attendance loaded = null;
        Assert.That(() => loaded = LoadA(), Throws.Nothing);

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }

    [Test]
    public void Load_저장된_칸_수가_9이면_예외_없이_처음_상태다()
    {
        // 준비: 칸 수 9를 직접 적는다.
        WriteRaw(9, "2026-01-01");

        // 실행: 불러온다.
        Attendance loaded = null;
        Assert.That(() => loaded = LoadA(), Throws.Nothing);

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }

    [Test]
    public void Load_저장된_칸_수가_음수_1이면_예외_없이_처음_상태다()
    {
        // 준비: 칸 수 -1을 직접 적는다.
        WriteRaw(-1, "2026-01-01");

        // 실행: 불러온다.
        Attendance loaded = null;
        Assert.That(() => loaded = LoadA(), Throws.Nothing);

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }

    [Test]
    public void Load_저장된_날짜_문자열이_읽을_수_없는_글자이면_예외_없이_처음_상태다()
    {
        // 준비: 읽을 수 없는 날짜 글자를 직접 적는다.
        WriteRaw(3, "abc");

        // 실행: 불러온다.
        Attendance loaded = null;
        Assert.That(() => loaded = LoadA(), Throws.Nothing);

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }

    [Test]
    public void Load_저장된_날짜가_yyyy_MM_dd_꼴이_아니면_예외_없이_처음_상태다()
    {
        // 준비: 슬래시로 쓴 날짜를 직접 적는다.
        WriteRaw(3, "2026/01/01");

        // 실행: 불러온다.
        Attendance loaded = null;
        Assert.That(() => loaded = LoadA(), Throws.Nothing);

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }

    [Test]
    public void Load_칸_수가_3인데_날짜가_비어_있으면_예외_없이_처음_상태다()
    {
        // 준비: 3칸에 빈 날짜를 직접 적는다.
        WriteRaw(3, "");

        // 실행: 불러온다.
        Attendance loaded = null;
        Assert.That(() => loaded = LoadA(), Throws.Nothing);

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }

    [Test]
    public void Load_칸_수가_0인데_날짜가_저장돼_있으면_예외_없이_처음_상태다()
    {
        // 준비: 0칸에 날짜를 직접 적는다.
        WriteRaw(0, "2026-01-01");

        // 실행: 불러온다.
        Attendance loaded = null;
        Assert.That(() => loaded = LoadA(), Throws.Nothing);

        // 확인: 0칸, 날짜 없음이어야 한다.
        Assert.That((loaded.ClaimedCount, loaded.LastClaimDate), Is.EqualTo((0, (DateTime?)null)));
    }
}
