using Cysharp.Threading.Tasks;

// 플레이어 데이터를 원격(게임 서버, Supabase)에서 받고 올리는 약속
public interface IPlayerDataSource
{
    // 데이터를 받아온다 (처음 접속한 유저면 빈 데이터)
    UniTask<PlayerData> LoadAsync();

    // 데이터를 올린다 (실패하면 예외)
    UniTask SaveAsync(PlayerData data);
}
