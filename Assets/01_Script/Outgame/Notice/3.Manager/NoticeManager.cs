using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    private INoticeRepository _noticeRepository;

    private List<NoticeDTO> _notices;

    protected override void Awake()
    {
        base.Awake();

        if (Instance != this)
        {
            return;
        }

        _noticeRepository = new NoticeRepository();
    }

    public async UniTask<List<NoticeDTO>> GetNoticesAsync(bool force = false)
    {
        if (_notices == null || force)
        {
            _notices = await _noticeRepository.LoadNotice();
        }

        return _notices;
    }

}