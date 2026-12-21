using System;
using System.Collections.Generic;
using System.Threading;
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
        // 팝업이 매니저보다 먼저 켜졌으면 매니저가 준비될 때까지 기다린다 (팝업이 사라지면 그만둔다)
        CancellationToken token = this.GetCancellationTokenOnDestroy();
        await UniTask.WaitUntil(() => NoticeManager.Instance != null, cancellationToken: token);

        List<NoticeDTO> notices = await NoticeManager.Instance.GetNoticesAsync();

        // 공지를 받는 동안 팝업이 사라졌으면(Play 중지, 씬 이동) 그리지 않는다
        if (this == null)
        {
            return;
        }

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