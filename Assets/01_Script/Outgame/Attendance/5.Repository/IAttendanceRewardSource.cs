using UnityEngine;

// 출석 보상 표를 어딘가에서 받아오는 약속 (매니저가 읽어간다)
public interface IAttendanceRewardSource
{
    // 표를 받아 돌려준다 (실패하면 예외)
    Awaitable<AttendanceRewardTable> Load();
}