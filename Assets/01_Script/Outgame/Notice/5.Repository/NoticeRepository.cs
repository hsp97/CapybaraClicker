using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;

public class NoticeRepository : INoticeRepository
{
    public async UniTask<List<NoticeDTO>> LoadNotice()
    {
        List<NoticeDTO> notices = await SupabaseApi.GetAllAsync<NoticeDTO>();
        return notices;
    }
}