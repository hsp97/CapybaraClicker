using UnityEngine;

// 피버 기획 값을 에셋으로 들고 있는 ScriptableObject.
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec;

    // 피버 기획 값
    public FeverSpec Spec => _spec;
}
