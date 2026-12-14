using System;
using UnityEngine;
using UnityEngine.Serialization;

// 출석 상태와 보상 표를 들고, 받기와 일차별 보상을 내보내는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 서버에서 표를 받지 못할 때 대신 쓰는 기본 표 에셋
    [SerializeField, FormerlySerializedAs("_rewardTable")]
    private AttendanceRewardTableSO _fallbackTable;

    private AttendanceRewardTable _rewardTable;
    private IAttendanceRewardSource _rewardSource;

    private IDateProvider _dateProvider;
    private IAttendanceRepository _repository;
    private Attendance _attendance;
    private DateTime _lastCheckedDate;

    // 수령에 성공할 때마다 한 번 알린다
    public event Action OnAttendanceChanged;

    // 출석 상태를 읽기 전용으로 내보낸다
    public IReadOnlyAttendance Attendance => _attendance;

    // 보상 표를 받았는지 돌려준다
    public bool IsRewardTableLoaded => _rewardTable != null;

    // 오늘 받을 수 있는지 돌려준다 (보상 표를 받기 전에는 받을 수 없다)
    public bool CanClaimToday => IsRewardTableLoaded && _attendance.CanClaim(_dateProvider.Today);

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
        _lastCheckedDate = _dateProvider.Today;

        // 보상 표를 서버에서 받아온다
        _rewardSource = new ServerAttendanceRewardSource();
        _ = LoadRewardTable();
    }

    // 이메일 계정의 출석 기록을 저장소에서 불러온다 (Load 전에는 처음 상태이고 저장하지 않는다)
    public void Load(string email)
    {
        // 이메일 계정의 저장소를 만들고 기록을 불러온다
        _repository = new PlayerPrefsAttendanceRepository(email);
        _attendance = _repository.Load();

        // 시계가 마지막 수령 날짜보다 이전이면 경고를 남긴다
        WarnIfClockRolledBack(_dateProvider.Today);
    }

    // 보상 표를 받아 들고 있고, 변경을 한 번 알린다
    private async Awaitable LoadRewardTable()
    {
        try
        {
            // 서버에서 표를 받는다
            _rewardTable = await _rewardSource.Load();
        }
        catch (Exception e)
        {
            // 받지 못하면 사유를 남기고 기본 표로 대체한다
            Debug.LogWarning($"출석 보상 표를 서버에서 받지 못해 기본 표를 씁니다. {e.Message}");
            UseFallbackTable();
        }

        // 표가 준비되었으면 UI가 다시 그리게 알린다
        if (_rewardTable != null)
        {
            OnAttendanceChanged?.Invoke();
        }
    }

    // 기본 표 에셋을 도메인 표로 바꿔 쓴다 (에셋이 없거나 규칙에 맞지 않으면 표 없이 둔다)
    private void UseFallbackTable()
    {
        // 기본 표가 연결되지 않았으면 알리고 끝낸다
        if (_fallbackTable == null)
        {
            Debug.LogError("AttendanceManager에 기본 보상 표(AttendanceRewardTableSO)가 연결되지 않았습니다.");
            return;
        }

        try
        {
            // 에셋을 표로 바꾼다 (규칙 검사는 표가 한다)
            _rewardTable = _fallbackTable.ToTable();
        }
        catch (InvalidOperationException e)
        {
            Debug.LogError($"기본 보상 표가 규칙에 맞지 않습니다. {e.Message}");
        }
    }

    // 앱으로 돌아왔을 때 날짜가 바뀌었으면 변경 이벤트를 한 번 낸다
    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱을 떠날 때나 Awake 전에는 아무것도 하지 않는다
        if (!hasFocus || _attendance == null)
        {
            return;
        }

        // 마지막으로 확인한 날짜와 같으면 알리지 않는다
        DateTime today = _dateProvider.Today;
        if (today == _lastCheckedDate)
        {
            return;
        }

        // 날짜가 바뀌었으면 기록하고, 시계 역행을 확인한 뒤 한 번 알린다
        _lastCheckedDate = today;
        WarnIfClockRolledBack(today);
        OnAttendanceChanged?.Invoke();
    }

    // 오늘이 마지막 수령 날짜보다 이전이면 경고 로그 한 줄을 남긴다
    private void WarnIfClockRolledBack(DateTime today)
    {
        // 마지막 수령 날짜가 있고 오늘보다 뒤이면 시계가 되돌려진 것이다
        if (_attendance.LastClaimDate.HasValue && _attendance.LastClaimDate.Value.Date > today.Date)
        {
            Debug.LogWarning("기기 시계가 마지막 출석 수령 날짜보다 이전입니다. 오늘은 보상을 받을 수 없습니다.");
        }
    }

    // day일차의 보상을 돌려준다 (표의 GetReward에 맡긴다)
    public Currency GetReward(int day)
    {
        // 보상 표를 받기 전에는 예외로 막는다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("출석 보상 표를 아직 받지 못했습니다.");
        }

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
        // 보상 표를 받기 전이거나 엔티티가 거절하면 알리지 않고 false를 돌려준다
        if (_rewardTable == null || !_attendance.TryClaim(_dateProvider.Today))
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
