using System;
using UnityEngine;

// 피버 기획 값(누름 횟수, 지속 시간, 대미지 배수)을 담는 클래스. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _pressesToFull;
    [SerializeField] private float _durationSeconds;
    [SerializeField] private double _damageMultiplier;

    // 게이지가 가득 차는 데 필요한 누름 횟수
    public int PressesToFull => _pressesToFull;

    // 피버가 지속되는 시간(초)
    public float DurationSeconds => _durationSeconds;

    // 피버 중 대미지에 곱하는 배수
    public double DamageMultiplier => _damageMultiplier;

    // 기획 값을 받아 만든다.
    public FeverSpec(int pressesToFull, float durationSeconds, double damageMultiplier)
    {
        // 받은 값을 그대로 담는다(검사는 Fever 생성자가 한다)
        _pressesToFull = pressesToFull;
        _durationSeconds = durationSeconds;
        _damageMultiplier = damageMultiplier;
    }
}
