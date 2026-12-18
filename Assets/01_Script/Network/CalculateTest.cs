using System.Collections;
using _01_Script.Network;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class CalculateTest : MonoBehaviour
{
    [SerializeField] private string _url = "https://www.google.com";
    [SerializeField] private string _port = "8000";
    [SerializeField] private string _operation = "calculcate/add";
    [SerializeField] private int _number1;
    [SerializeField] private int _number2;

    private void Start()
    {
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        // HTTP 웹서버는
        // 요청(Request) 를 보내면
        // 응답(Response) 를 주는 약속을 가지고 있다.
        _url = $"http://{LocalDB.Ip}:{LocalDB.Port}/{_operation}?number1={_number1}&number2={_number2}";
        UnityWebRequest request = UnityWebRequest.Get(_url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"텍스트를 받지 못했습니다. {request.result}, {request.error}");
            yield break;
        }

        Debug.Log(request.downloadHandler.text);
    }
}

