using System;
using UnityEngine;

// 출석 보상 표를 들고, 일차별 보상을 내보내는 매니저 (이슈 1 범위)
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 표가 연결되어 있는지와 표의 규칙을 시작할 때 확인한다
    protected override void Awake()
    {
        // 싱글톤으로 등록하고, 중복된 인스턴스면 확인을 건너뛴다
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 표가 연결되지 않았으면 무엇이 빠졌는지 알린다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceManager에 AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 표의 줄 수, 종류, 수량을 확인한다
        _rewardTable.Validate();
    }

    // day일차의 보상을 돌려준다 (표의 GetReward에 맡긴다)
    public Currency GetReward(int day)
    {
        // 범위 검사와 변환은 표에 맡긴다
        return _rewardTable.GetReward(day);
    }
}
