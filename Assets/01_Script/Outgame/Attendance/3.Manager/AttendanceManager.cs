using System;
using UnityEngine;

// 출석 상태와 보상 표를 들고, 받기와 일차별 보상을 내보내는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private IDateProvider _dateProvider;
    private IAttendanceRepository _repository;
    private Attendance _attendance;

    // 수령에 성공할 때마다 한 번 알린다
    public event Action OnAttendanceChanged;

    // 출석 상태를 읽기 전용으로 내보낸다
    public IReadOnlyAttendance Attendance => _attendance;

    // 오늘 받을 수 있는지 돌려준다
    public bool CanClaimToday => _attendance.CanClaim(_dateProvider.Today);

    // 오늘 받을 일차를 돌려준다
    public int TodayDay => _attendance.GetTodayDay(_dateProvider.Today);

    // 날짜 제공자와 출석 상태를 만들고, 표가 연결되어 있는지와 표의 규칙을 시작할 때 확인한다
    protected override void Awake()
    {
        // 싱글톤으로 등록하고, 중복된 인스턴스면 확인을 건너뛴다
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 날짜 제공자와 출석 상태를 만든다
        _dateProvider = new DeviceDateProvider();
        _attendance = new Attendance();

        // 표가 연결되지 않았으면 무엇이 빠졌는지 알린다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceManager에 AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 표의 줄 수, 종류, 수량을 확인한다
        _rewardTable.Validate();
    }

    // 이메일 계정의 출석 기록을 저장소에서 불러온다 (Load 전에는 처음 상태이고 저장하지 않는다)
    public void Load(string email)
    {
        // 이메일 계정의 저장소를 만들고 기록을 불러온다
        _repository = new PlayerPrefsAttendanceRepository(email);
        _attendance = _repository.Load();
    }

    // day일차의 보상을 돌려준다 (표의 GetReward에 맡긴다)
    public Currency GetReward(int day)
    {
        // 범위 검사와 변환은 표에 맡긴다
        return _rewardTable.GetReward(day);
    }

    // day일차 칸의 상태를 돌려준다
    public AttendanceSlotState GetSlotState(int day)
    {
        // 판정은 엔티티에 맡긴다
        return _attendance.GetSlotState(day, _dateProvider.Today);
    }

    // 받기를 시도하고, 성공하면 OnAttendanceChanged를 내고 true를 돌려준다
    public bool TryClaim()
    {
        // 엔티티가 거절하면 알리지 않고 false를 돌려준다
        if (!_attendance.TryClaim(_dateProvider.Today))
        {
            return false;
        }

        // 불러온 저장소가 있으면 바뀐 기록을 저장한다
        _repository?.Save(_attendance);

        // 수령에 성공했으면 변경을 알린다
        OnAttendanceChanged?.Invoke();
        return true;
    }
}
