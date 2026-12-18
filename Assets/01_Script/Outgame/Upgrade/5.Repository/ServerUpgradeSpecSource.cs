using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

// 게임 서버(FastAPI)의 /spec에서 업그레이드 기획 값을 받아오는 구현
public class ServerUpgradeSpecSource : IUpgradeSpecSource
{
    private readonly string _token;

    public ServerUpgradeSpecSource(string token)
    {
        _token = token;
    }

    public async UniTask<IReadOnlyList<UpgradeSpec>> LoadAsync()
    {
        // 1. 서버에서 표를 받는다
        ServerResponse response = await ServerApi.GetAsync("/spec");

        // 2. 실패하면 예외로 알린다 (받는 쪽이 기본 에셋으로 대신한다)
        if (!response.IsSuccess)
        {
            throw new Exception($"업그레이드 기획 값 요청에 실패했습니다. (HTTP {response.StatusCode})");
        }

        // 3. 줄마다 도메인 기획 값으로 바꾸고 검사한다
        List<UpgradeSpecRow> rows = JsonConvert.DeserializeObject<List<UpgradeSpecRow>>(response.Body);
        return UpgradeSpecMapper.ToSpecs(rows);
    }
}
