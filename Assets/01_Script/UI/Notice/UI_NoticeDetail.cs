using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_NoticeDetail : MonoBehaviour
{
    public TextMeshProUGUI NoticeTypeTag;
    public TextMeshProUGUI Title;
    public TextMeshProUGUI DescriptionText;

    [SerializeField] private UI_NoticePopup _noticePopup;
    [SerializeField] private Button _goListButton;
    [SerializeField] private Button _closeButton;

    private void Awake()
    {
        _goListButton.onClick.AddListener(GoListPopup);
        _closeButton.onClick.AddListener(OnCloseButtonClick);
    }

    private void GoListPopup()
    {
        gameObject.SetActive(false);
        _noticePopup.gameObject.SetActive(true);
    }

    private void OnCloseButtonClick()
    {
        gameObject.SetActive(false);
        _noticePopup.gameObject.SetActive(false);
    }

    public void Show(NoticeDTO notice)
    {
        NoticeTypeTag.text = notice.Type;
        Title.text = notice.Title;
        DescriptionText.text = notice.Description;
        gameObject.SetActive(true);
    }
}
