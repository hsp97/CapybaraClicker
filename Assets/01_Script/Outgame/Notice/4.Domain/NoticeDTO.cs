using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

[Table("T_NOTICES")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("title")] public string Title { get; set; }
    [Column("type")] public string Type { get; set; }
    [Column("description")] public string Description { get; set; }
}