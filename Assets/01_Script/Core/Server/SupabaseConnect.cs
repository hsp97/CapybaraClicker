using _01_Script.Network;
using Cysharp.Threading.Tasks;
using Supabase;

// Supabase Client를 하나만 만들어 들고 있는 클래스 (인증과 저장소가 같은 Client를 공유한다)
public class SupabaseConnect
{
    public Client Client { get; }

    private bool _isInitialized;

    public SupabaseConnect()
    {
        SupabaseOptions options = new SupabaseOptions
        {
            AutoRefreshToken = true,
            AutoConnectRealtime = false
        };
        Client = new Client(SupabaseDB.Url, SupabaseDB.Key, options);
    }

    // 커넥트 (이미 했으면 다시 하지 않는다)
    public async UniTask InitializeAsync()
    {
        if (_isInitialized)
        {
            return;
        }

        await Client.InitializeAsync();
        _isInitialized = true;
    }
}
