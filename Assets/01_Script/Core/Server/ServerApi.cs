// 게임 API 서버에 요청을 보내고 응답(ServerResponse)를 반환하는 정적 클래스

using System;
using System.Net;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

public class ServerApi
{
    // 서버 주소
    private const string BaseUrl = "https://capybara-server-vaqx.onrender.com";

    // 응답을 기다리는 최대 시간(초). 서버가 잠들어 있어도 끝없이 기다리지 않게 한다.
    private const int TimeoutSeconds = 10;

    // 유니테스크랑 기존 c# 테스크를 좀 더 유니티에 맞게 개조한 외부 라이브러리
    // - 클래스 대신 구조체를 사용함으로써 매번 메모리 힙 할당 x
    // - 유니티 이벤트 사이클에 맞춘 여러 추가 비동기 함수들이 있음
    public async static UniTask<ServerResponse> GetAsync(string path, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. Get 요청을 보낸다.
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            // 시간 제한을 건다.
            request.timeout = TimeoutSeconds;

            // 3. 요청을 보낸다.
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", $"Bearer {token}");
                }

                // 토큰이 없어도 요청은 보낸다
                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다:{path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public async static UniTask<ServerResponse> PostAsync(string path, string json, string token = null)
    {
        string finalUrl = BaseUrl + path;

        using (UnityWebRequest request = UnityWebRequest.Post(finalUrl, json, "application/json"))
        {
            // 시간 제한을 건다.
            request.timeout = TimeoutSeconds;

            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", $"Bearer {token}");
                }
                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다:{path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    // public async static UniTask<ServerResponse> GetSupaBaseAsync()
}