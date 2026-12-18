using System.Globalization;
using System.Threading.Tasks;
using _01_Script.Network;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Calculate/Add 가 반환해주는 JSON <-> Class 직렬화 객체
[System.Serializable]
public class CalculateResult
{
    public float result;
}

public class UI_Calculate : MonoBehaviour
{
    private enum buttonType
    {
        add,
        sub,
        mul,
        div
    }

    private string _url;
    [SerializeField] private string _operation = "calculcate";
    [SerializeField] private Button _plusButton;
    [SerializeField] private Button _minusButton;
    [SerializeField] private Button _multiplyButton;
    [SerializeField] private Button _divideButton;
    [SerializeField, FormerlySerializedAs("number1Text")] private TMP_InputField _number1Text;
    [SerializeField, FormerlySerializedAs("number2Text")] private TMP_InputField _number2Text;
    [SerializeField, FormerlySerializedAs("resultText")] private TextMeshProUGUI _resultText;


    private void Start()
    {
        _plusButton.onClick.AddListener(() => CalculateButtonClick(buttonType.add));
        _minusButton.onClick.AddListener(() => CalculateButtonClick(buttonType.sub));
        _multiplyButton.onClick.AddListener(() => CalculateButtonClick(buttonType.mul));
        _divideButton.onClick.AddListener(() => CalculateButtonClick(buttonType.div));
    }

    private async Task<string> GetCalculateAsync(int number1, int number2, buttonType type)
    {
        // HTTP 웹서버는
        // 요청(Request) 를 보내면
        // 응답(Response) 를 주는 약속을 가지고 있다.
        _url = $"http://{LocalDB.Ip}:{LocalDB.Port}/{_operation}/{type}?number1={number1}&number2={number2}";


        UnityWebRequest request = UnityWebRequest.Get(_url);

        await request.SendWebRequest(); // 최종 반환 형태는 실행 중 인 작업

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            return null;
        }

        return request.downloadHandler.text;
    }

    private async void CalculateButtonClick(buttonType type)
    {
        if (!int.TryParse(_number1Text.text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value1)
            || !int.TryParse(_number2Text.text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value2))
        {
            _resultText.text = "정수를 입력하세요.";
            return;
        }

        if (type == buttonType.div && value2 == 0)
        {
            _resultText.text = "0으로 나눌 수 없습니다.";
            return;
        }

        // 1. 결과값을 네트워크로 받아오고
        string result = await GetCalculateAsync(value1, value2, type);

        // 2. 그 결과값을 UI에 적용하고 싶다.
        string jsonText = result;
        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(jsonText);
        _resultText.text = calculateResult.result.ToString();
    }
}

