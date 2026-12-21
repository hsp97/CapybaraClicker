using System;
using Cysharp.Threading.Tasks;

public class ServerClockTest
{
    private async void Start()
    {
        DateTime now = DateTime.Now;
        ServerResponse res = await ServerApi.GetAsync("/time");

        await ServerClock.SyncAsync();
        DateTime serverNow = ServerClock.Now;

        await UniTask.Delay(2154);

        DateTime serverNow2 = ServerClock.Now;
    }
}