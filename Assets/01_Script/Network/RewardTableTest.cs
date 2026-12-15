using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class AttendanceRewardTest
{
    public int day;
    public string type;
    public int amount;
}

[System.Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceReward> rewards;
}

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        ServerResponse response = await ServerApi.GetAsync("tables/attendance_reward");

        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);
        foreach (AttendanceReward reward in table.rewards)
        {
            Debug.Log(reward);
        }
    }
}
