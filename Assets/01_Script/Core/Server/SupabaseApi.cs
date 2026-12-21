using System.Collections.Generic;
using _01_Script.Network;
using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;

public class SupabaseApi
{
    public static async UniTask<List<T>> GetAllAsync<T>() where T : BaseModel, new()
    {
        var supabase = new Client(SupabaseDB.Url, SupabaseDB.Key);

        var datas = await supabase.From<T>().Get();

        return datas.Models;
    }
}