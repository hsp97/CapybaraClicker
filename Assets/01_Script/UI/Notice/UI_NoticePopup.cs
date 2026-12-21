using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class UI_NoticePopup : MonoBehaviour
{

    [SerializeField] private Button _closetButton;
    [SerializeField] private GameObject _contentList;

    // UI_NoticePopup
    [SerializeField] private UI_NoticeItem _noticeItem;   // 프리팹 에셋 (씬 참조 없음)
    [SerializeField] private UI_NoticeDetail _detail;

    private void Awake()
    {
        _closetButton.onClick.AddListener(OnCloseButtonClick);
    }

    private void OnEnable()
    {
        Refresh().Forget();
    }

    private void Clear()
    {
        if (_contentList.transform.childCount == 0) return;

        for (int i = _contentList.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(_contentList.transform.GetChild(i).gameObject);
        }
    }

    private async UniTaskVoid Refresh()
    {
        List<NoticeDTO> notices = await NoticeManager.Instance.GetNoticesAsync();
        Clear();
        foreach (var notice in notices)
        {
            UI_NoticeItem noticeItem = Instantiate(_noticeItem, _contentList.transform);
            noticeItem.Init(notice, OpenDetail);
        }
    }

    private void OpenDetail(NoticeDTO notice)
    {
        gameObject.SetActive(false);
        _detail.Show(notice);
    }

    private void OnCloseButtonClick()
    {
        gameObject.SetActive(false);
    }
}