using System;
using System.Collections.Generic;
using UnityEngine;

// 서버에서 보상 표를 받지 못할 때 쓰는 기본 출석 보상 표 에셋 (목록 순서가 일차다)
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<Entry> _rewards = new List<Entry>();

    // 에셋의 한 줄을 도메인 표로 바꿔 돌려준다 (줄 수와 종류, 수량 규칙 검사는 표를 만들 때 한다)
    public AttendanceRewardTable ToTable()
    {
        // 줄마다 도메인 보상으로 바꾼다
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        foreach (Entry entry in _rewards)
        {
            rewards.Add(new AttendanceReward(entry.Type, entry.Amount));
        }

        // 규칙 검사는 표의 생성자에 맡긴다
        return new AttendanceRewardTable(rewards);
    }

    // 에셋에 적는 보상 한 줄
    [Serializable]
    private class Entry
    {
        [SerializeField] private CurrencyType _type;
        [SerializeField] private double _amount;

        public CurrencyType Type => _type;

        public double Amount => _amount;
    }
}
