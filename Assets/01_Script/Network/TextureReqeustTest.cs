using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class TextureReqeustTest : MonoBehaviour
{
    [SerializeField] private string _url = "https://www.google.com";
    [SerializeField] private RawImage _rawImage;
    private void Start()
    {
        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        // HTTP 웹서버는
        // 요청(Request) 를 보내면
        // 응답(Response) 를 주는 약속을 가지고 있다.
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"이미지를 받지 못했습니다. {request.result}, {request.error}");
            yield break;
        }

        Debug.Log(request.downloadHandler.text);
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);
    }
}
