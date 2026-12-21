using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerClockTest : MonoBehaviour
{
    private async void Start()
    {
        DateTime now = DateTime.Now;
        ServerResponse res = await ServerApi.GetAsync("/time");

        await ServerClock.SyncAsync();
        DateTime serverNow = ServerClock.Now;
        Debug.Log(serverNow);

        await UniTask.Delay(2154);

        DateTime serverNow2 = ServerClock.Now;
        Debug.Log(serverNow2);
    }
}