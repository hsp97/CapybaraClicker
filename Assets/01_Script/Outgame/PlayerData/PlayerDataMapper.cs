using System.Text.Json.Nodes;
using Newtonsoft.Json;

// PlayerData(도메인)와 저장 형태(JSON 글자, 테이블 줄)를 서로 바꾸는 변환기 (게임 서버와 Supabase 저장소가 함께 쓴다)
public static class PlayerDataMapper
{
    // 도메인 데이터를 JSON 글자로 바꾼다 (enum 키 Dictionary는 이름 글자가 된다)
    public static string ToJson(PlayerData data)
    {
        return JsonConvert.SerializeObject(data);
    }

    // JSON 글자를 도메인 데이터로 바꾼다 (비어 있으면 처음 접속한 유저로 보고 빈 데이터를 준다)
    public static PlayerData FromJson(string json)
    {
        return JsonConvert.DeserializeObject<PlayerData>(json) ?? new PlayerData();
    }

    // 도메인 데이터를 테이블 줄로 바꾼다
    public static PlayerDataRow ToRow(string userId, PlayerData data)
    {
        return new PlayerDataRow
        {
            UserId = userId,
            Data = JsonNode.Parse(ToJson(data)).AsObject()
        };
    }

    // 테이블 줄을 도메인 데이터로 바꾼다 (줄이나 data가 없으면 빈 데이터)
    public static PlayerData ToPlayerData(PlayerDataRow row)
    {
        if (row?.Data == null)
        {
            return new PlayerData();
        }

        return FromJson(row.Data.ToJsonString());
    }
}
