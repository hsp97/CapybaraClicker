using System;

// 서버가 보내는 출석 보상 한 줄 (CSV라 값이 모두 글자다)
[Serializable]
public class AttendanceRewardDto
{
    public string day;
    public string type;
    public string amount;
}