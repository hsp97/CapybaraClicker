using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 업그레이드 기획 값 표를 받아오는 약속
public interface IUpgradeSpecSource
{
    // 표 전체를 받아온다 (실패하면 예외)
    UniTask<IReadOnlyList<UpgradeSpec>> LoadAsync();
}
