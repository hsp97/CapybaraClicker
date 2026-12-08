// 출석 칸 하나의 상태
public enum AttendanceSlotState
{
    Claimed, // 이미 받은 칸
    Ready,   // 오늘 받을 수 있는 칸
    Locked   // 아직 받을 수 없는 칸
}
