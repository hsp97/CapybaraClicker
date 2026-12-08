using System;
using UnityEngine;

// 피버 게이지 상태를 들고 바꾸는 유일한 창구인 매니저.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _specTable;

    private Fever _fever;

    // 바깥에 내보내는 읽기 전용 피버 상태
    public IReadOnlyFever Current => _fever;

    // 피버 상태가 바뀌면 알린다
    public event Action OnFeverChanged;

    protected override void Awake()
    {
        // 싱글톤을 등록하고, 중복 인스턴스면 건너뛴다
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 기획 값 에셋이 비었으면 무엇이 비었는지 적어 예외를 던진다
        if (_specTable == null)
        {
            throw new InvalidOperationException("FeverManager의 _specTable(FeverSpecSO)이 연결되지 않았습니다.");
        }

        // 기획 값으로 피버 엔티티를 만든다
        _fever = new Fever(_specTable.Spec);
    }

    private void Update()
    {
        // 피버가 끝난 프레임에만 알린다
        if (_fever.Tick(Time.deltaTime))
        {
            OnFeverChanged?.Invoke();
        }
    }

    // 손으로 누른 횟수를 하나 올리고, 바뀌었으면 알린다.
    public void AddPress()
    {
        // 엔티티가 바뀌었다고 답하면 이벤트로 알린다
        if (_fever.AddPress())
        {
            OnFeverChanged?.Invoke();
        }
    }
}
