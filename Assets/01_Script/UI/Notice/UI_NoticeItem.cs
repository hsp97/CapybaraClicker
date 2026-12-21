using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_NoticeItem : MonoBehaviour
{
    public TextMeshProUGUI Title;
    public TextMeshProUGUI DescriptionText;
    public TextMeshProUGUI NoticeTypeTag;
    [SerializeField] private Button _button;

    public void Init(NoticeDTO dto, Action<NoticeDTO> onClick)
    {
        Title.text = dto.Title;
        DescriptionText.text = dto.Description;
        NoticeTypeTag.text = dto.Type;
        _button.onClick.AddListener(() => onClick(dto));
    }
}