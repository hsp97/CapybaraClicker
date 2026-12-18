using System.Text.Json.Nodes;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

// Supabase T_PLAYER_DATA 테이블로 플레이어 데이터를 주고받는 구현 (2티어)
public class SupabasePlayerDataSource : IPlayerDataSource
{
    private readonly SupabaseConnect _connect;

    public SupabasePlayerDataSource(SupabaseConnect connect)
    {
        _connect = connect;
    }

    public async UniTask<PlayerData> LoadAsync()
    {
        // 1. 로그인한 유저의 한 줄만 가져온다 (RLS가 남의 줄은 막는다)
        string userId = _connect.Client.Auth.CurrentUser.Id;
        PlayerDataRow row = await _connect.Client.From<PlayerDataRow>()
            .Where(r => r.UserId == userId)
            .Single();

        // 2. 줄이 없으면 처음 접속한 유저이므로 빈 데이터로 시작한다
        if (row?.Data == null)
        {
            return new PlayerData();
        }

        // 3. 열의 JSON 글자를 Newtonsoft로 PlayerData(enum 키 Dictionary)로 바꾼다
        return JsonConvert.DeserializeObject<PlayerData>(row.Data.ToJsonString()) ?? new PlayerData();
    }

    public async UniTask SaveAsync(PlayerData data)
    {
        // 1. PlayerData를 Newtonsoft로 글자로 만들고 SDK가 쓰는 JsonObject로 바꾼다
        JsonObject json = JsonNode.Parse(JsonConvert.SerializeObject(data)).AsObject();

        // 2. 없으면 만들고 있으면 덮어쓴다 (유저당 한 줄)
        PlayerDataRow row = new PlayerDataRow
        {
            UserId = _connect.Client.Auth.CurrentUser.Id,
            Data = json
        };
        await _connect.Client.From<PlayerDataRow>().Upsert(row);
    }
}
