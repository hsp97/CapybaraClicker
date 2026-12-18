using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// Supabase T_UPGRADE_SPECS 테이블에서 업그레이드 기획 값을 받아오는 구현
public class SupabaseUpgradeSpecSource : IUpgradeSpecSource
{
    private readonly SupabaseConnect _connect;

    public SupabaseUpgradeSpecSource(SupabaseConnect connect)
    {
        _connect = connect;
    }

    public async UniTask<IReadOnlyList<UpgradeSpec>> LoadAsync()
    {
        // 1. 표 전체를 받는다 (로그인한 유저만 읽을 수 있다)
        var response = await _connect.Client.From<UpgradeSpecRow>().Get();

        // 2. 도메인 기획 값으로 바꾸고 검사한다 (권한이 없으면 에러 없이 빈 목록이 와서 예외가 난다)
        return UpgradeSpecMapper.ToSpecs(response.Models);
    }
}
