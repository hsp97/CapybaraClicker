using System;
using UnityEngine;

// 출석 한 칸의 보상 기획 값 (Inspector에서 넣고 코드에서는 읽기만 한다)
[Serializable]
public class AttendanceReward
{
    public AttendanceReward(CurrencyType type, double amount)
    {
        Type = type;
        Amount = amount;
    }

    // 보상 재화 종류
    public CurrencyType Type { get; }

    // 보상 수량
    public double Amount { get; }
}
