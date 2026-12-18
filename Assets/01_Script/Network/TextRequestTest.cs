using System.Collections;
using _01_Script.Network;
using UnityEngine;
using UnityEngine.Networking;

// 웹 서버가 제공해주는 텍스트를 받아온다
public class TextRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "";
    [SerializeField] private string _path = "/";
    private void Start()
    {
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        // HTTP 웹서버는
        // 요청(Request) 를 보내면
        // 응답(Response) 를 주는 약속을 가지고 있다.
        UnityWebRequest request = UnityWebRequest.Get(_url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"텍스트를 받지 못했습니다. {request.result}, {request.error}");
            yield break;
        }

        Debug.Log(request.downloadHandler.text);
    }

    private IEnumerator GetTableData()
    {
        // Config의 ip와 port로 서버 주소를 만든다
        string url = $"http://{LocalDB.Ip}:{LocalDB.Port}{_path}";
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"텍스트를 받지 못했습니다. {request.result}, {request.error}");
            yield break;
        }

        Debug.Log(request.downloadHandler.text);
    }
}
