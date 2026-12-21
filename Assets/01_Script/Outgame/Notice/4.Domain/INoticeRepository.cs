using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;

public interface INoticeRepository
{
    UniTask<List<NoticeDTO>> LoadNotice();
}