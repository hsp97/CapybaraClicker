// 출석 기록을 저장하고 불러오는 저장소
public interface IAttendanceRepository
{
    // 출석 기록을 저장한다
    void Save(Attendance attendance);

    // 저장된 출석 기록을 불러온다
    Attendance Load();
}
