using System.Text.Json.Nodes;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase T_PLAYER_DATA 테이블의 한 줄 (유저당 한 줄, 저장소 계층 밖으로 내보내지 않는다)
// - 열 정의만 두고, 도메인과의 변환은 PlayerDataMapper가 맡는다
[Table("T_PLAYER_DATA")]
public class PlayerDataRow : BaseModel
{
    [PrimaryKey("f_user_id", true)]
    public string UserId { get; set; }

    // SDK가 System.Text.Json으로 읽고 쓰므로 Newtonsoft의 JObject는 쓸 수 없다
    [Column("f_data")]
    public JsonObject Data { get; set; }
}
