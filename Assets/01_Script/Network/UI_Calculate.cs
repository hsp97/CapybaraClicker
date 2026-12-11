using System;
using System.Collections;
using System.Globalization;
using _01_Script.Network;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

public enum buttonType
{
    add,
    sub,
    mul,
    div
}

public class UI_Calculate : MonoBehaviour
{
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

    private IEnumerator GetCalcuate(int number1, int number2, buttonType type)
    {
        // HTTP 웹서버는
        // 요청(Request) 를 보내면
        // 응답(Response) 를 주는 약속을 가지고 있다.


        _url = $"http://{Config.Ip}:{Config.Port}/{_operation}/{type}?number1={number1}&number2={number2}";

        UnityWebRequest request = UnityWebRequest.Get(_url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"텍스트를 받지 못했습니다. {request.result}, {request.error}");
            yield break;
        }
        _resultText.text = request.downloadHandler.text;
    }

    private void CalculateButtonClick(buttonType type)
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

        StartCoroutine(GetCalcuate(value1, value2, type));
    }
}

