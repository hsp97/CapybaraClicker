using System;
using System.Globalization;
using UnityEngine;

// 게임 서버에서 출석 보상 표를 받아 도메인 표로 바꿔 주는 구현
public class ServerAttendanceRewardSource : IAttendanceRewardSource
{
    private const string TableName = "AttendanceRewardTable";

    public async Awaitable<AttendanceRewardTable> Load()
    {
        // 서버에서 JSON 글자를 받는다
        string json = await TableRequest.Get(TableName);

        // 개수가 맞지 않으면 잘린 것으로 본다
        TableResponse<AttendanceRewardDTO> response = JsonUtility.FromJson<TableResponse<AttendanceRewardDTO>>(json);
        if (response.items == null || response.items.Length != response.count)
        {
            throw new InvalidOperationException("출석 보상 응답이 일부만 도착했습니다.");
        }

        // 줄 순서대로 글자를 값으로 바꾼다 (잘못된 글자면 FormatException)
        AttendanceReward[] rewards = new AttendanceReward[response.items.Length];
        for (int i = 0; i < rewards.Length; i++)
        {
            AttendanceRewardDTO dto = response.items[i];
            rewards[i] = new AttendanceReward(
                Enum.Parse<CurrencyType>(dto.type),
                double.Parse(dto.amount, CultureInfo.InvariantCulture));
        }

        // 줄 수와 종류, 수량 규칙 검사는 표를 만들 때 한다
        return new AttendanceRewardTable(rewards);
    }
}