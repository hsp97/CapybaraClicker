using System;
using System.Collections;
using _01_Script.Network;
using UnityEngine;
using UnityEngine.Networking;

// 웹 서버가 제공해주는 텍스트를 받아온다
public class TableRequest : MonoBehaviour
{
    [SerializeField] private string _url = "";
    [SerializeField] private string _path = "/";

    // 응답을 기다리는 최대 시간(초). 서버가 잠들어 있어도 끝없이 기다리지 않게 한다.
    private const int TimeoutSeconds = 10;

    public static async Awaitable<string> Get(string tableName)
    {
        // Config의 ip와 port로 서버 주소를 만든다
        using UnityWebRequest request = UnityWebRequest.Get($"http://{LocalDB.Ip}:{LocalDB.Port}/tables/{tableName}");

        // 시간 제한을 걸고 요청을 보낸다
        request.timeout = TimeoutSeconds;
        await request.SendWebRequest();

        // 실패하면 사유를 담아 예외로 알린다
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException($"{request.result}, {request.error}");
        }

        return request.downloadHandler.text;
    }
}
