namespace _01_Script.Network
{
    // 서버 접속 정보를 모아둔 구조체
    public struct LocalDB
    {
        public const string Ip = "localhost";
        public const int Port = 8000;
    }

    public struct GameServer
    {
        // 배포한 게임 서버(FastAPI) 주소
        public const string Url = "https://capybara-server-vaqx.onrender.com";
    }

    public struct SupabaseDB
    {
        public const string Url = "https://hiizxyswmjwsghiikkrq.supabase.co";
        public const string Key = "sb_publishable_6ii8Huuzke09KSxFA5IJlg__B3UvM74";
    }
}