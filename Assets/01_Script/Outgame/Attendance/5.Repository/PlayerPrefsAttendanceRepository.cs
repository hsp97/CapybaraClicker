using System;
using System.Globalization;
using UnityEngine;

// 출석 기록을 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _email;

    // 이메일이 null이거나 빈 문자열이면 ArgumentException
    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 비어 있으면 예외를 던진다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 계정 키에 쓸 이메일을 담는다
        _email = email;
    }

    // 출석 기록을 저장한다 (PlayerPrefs.Save는 하지 않는다)
    public void Save(Attendance attendance)
    {
        // 날짜가 없으면 빈 문자열, 있으면 yyyy-MM-dd로 바꾼다
        string date = attendance.LastClaimDate.HasValue
            ? attendance.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
            : string.Empty;

        // 칸 수와 날짜를 계정 키로 적는다
        PlayerPrefs.SetInt($"Attendance_{_email}_ClaimedCount", attendance.ClaimedCount);
        PlayerPrefs.SetString($"Attendance_{_email}_LastClaimDate", date);
    }

    // 저장된 출석 기록을 불러온다 (없거나 깨졌으면 처음 상태)
    public Attendance Load()
    {
        // 저장된 칸 수와 날짜 글자를 읽는다
        int count = PlayerPrefs.GetInt($"Attendance_{_email}_ClaimedCount", 0);
        string dateText = PlayerPrefs.GetString($"Attendance_{_email}_LastClaimDate", string.Empty);

        // 날짜 글자가 있으면 yyyy-MM-dd로 읽고, 읽히지 않으면 처음 상태다
        DateTime? date = null;
        if (!string.IsNullOrEmpty(dateText))
        {
            if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                return new Attendance();
            }

            date = parsed;
        }

        // 값 생성자의 검사에 걸리는 깨진 값은 처음 상태로 바로잡는다
        try
        {
            return new Attendance(count, date);
        }
        catch (ArgumentException)
        {
            return new Attendance();
        }
    }
}
