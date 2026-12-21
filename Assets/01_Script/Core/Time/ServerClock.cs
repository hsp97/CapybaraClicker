using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public static class ServerClock
{
    private static DateTime _serverTime;
    public static DateTime Now => _serverTime.AddSeconds(Time.realtimeSinceStartupAsDouble - _receivedAt);

    private static double _receivedAt;
    public static async UniTask SyncAsync()
    {
        ServerResponse res = await ServerApi.GetAsync("/time");
        ServerTime serverTime = JsonUtility.FromJson<ServerTime>(res.Body);

        _receivedAt = Time.realtimeSinceStartupAsDouble;
        _serverTime = DateTime.Parse(serverTime.now);

    }
}