using System;
using System.Collections.Generic;
using Unity.VisualScripting;

// 1~7일차 출석 보상 목록을 담는 테이블
public class AttendanceRewardTable
{
    public const int DayCount = 7;

    private readonly AttendanceReward[] _rewards;

    // 일차 순서대로 담긴 보상 목록
    // 표가 7줄이고 줄마다 종류와 수량이 맞는지 확인하고, 틀리면 InvalidOperationException을 던진다
    public AttendanceRewardTable(IReadOnlyList<AttendanceReward> rewards)
    {
        if (rewards.Count != DayCount)
        {
            throw new InvalidOperationException($"출석 보상 표는 {DayCount}줄이어야 합니다. (현재 {rewards.Count}줄)");
        }

        for (int i = 0; i < rewards.Count; i++)
        {
            // 재화 종류가 Count가 아닌 정의된 값인지 확인한다
            CurrencyType type = rewards[i].Type;
            if (type == CurrencyType.Count || !Enum.IsDefined(typeof(CurrencyType), type))
            {
                throw new InvalidOperationException($"{i + 1}일차: 정의되지 않은 재화 종류입니다. (현재 {type})");
            }

            // 수량이 0보다 큰 유한한 수인지 확인한다
            double amount = rewards[i].Amount;
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
            {
                throw new InvalidOperationException($"{i + 1}일차: 수량은 0보다 큰 유한한 수여야 합니다. (현재 {amount})");
            }
        }

        _rewards = new AttendanceReward[DayCount];
        for (int i = 0; i < DayCount; i++)
        {
            _rewards[i] = rewards[i];
        }
    }

    // day일차(1~7)의 보상을 Currency로 돌려준다
    public Currency GetReward(int day)
    {
        // 일차가 1~7 안인지 확인한다
        if (day < 1 || day > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{DayCount} 사이여야 합니다.");
        }

        // 그 일차의 줄을 Currency로 바꿔 돌려준다
        AttendanceReward reward = _rewards[day - 1];
        return new Currency(reward.Type, reward.Amount);
    }
}
