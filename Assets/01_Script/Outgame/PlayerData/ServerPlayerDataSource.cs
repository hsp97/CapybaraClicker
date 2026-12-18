using System;
using Cysharp.Threading.Tasks;

// 게임 서버(FastAPI)의 /player로 플레이어 데이터를 주고받는 구현
public class ServerPlayerDataSource : IPlayerDataSource
{
    private readonly string _token;

    public ServerPlayerDataSource(string token)
    {
        _token = token;
    }

    public async UniTask<PlayerData> LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player", _token);

        if (!response.IsSuccess)
        {
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }

        return PlayerDataMapper.FromJson(response.Body);
    }

    public async UniTask SaveAsync(PlayerData data)
    {
        ServerResponse response = await ServerApi.PostAsync("/player", PlayerDataMapper.ToJson(data), _token);

        if (!response.IsSuccess)
        {
            throw new Exception("서버 데이터 저장에 실패했습니다");
        }
    }
}
