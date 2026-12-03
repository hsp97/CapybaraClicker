using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드
public static class NumberExtension
{
    private static readonly string[] Units = { "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 1000 이상이면 1000으로 나누며 붙일 단위를 정한다
        int unitIndex = -1;
        double scaled = value;
        while (scaled >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 자릿수에 맞춰 반올림한다
        double rounded = Math.Round(scaled, GetDecimals(scaled, unitIndex), MidpointRounding.AwayFromZero);

        // 반올림해서 1000이 되면 다음 단위로 올린다
        if (rounded >= 1000 && unitIndex < Units.Length - 1)
        {
            rounded /= 1000;
            unitIndex++;
        }

        // 반올림한 값 기준으로 소수 자릿수를 다시 정해 마침표 소수점으로 적는다
        string number = rounded.ToString("F" + GetDecimals(rounded, unitIndex), CultureInfo.InvariantCulture);

        // 단위가 없으면 숫자만, 있으면 단위를 붙여 돌려준다
        return unitIndex < 0 ? number : number + Units[unitIndex];
    }

    // 줄인 값의 크기에 따라 소수 자릿수를 정한다
    private static int GetDecimals(double scaled, int unitIndex)
    {
        // 단위가 없으면 소수 없이 적는다
        if (unitIndex < 0)
        {
            return 0;
        }

        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리
        if (scaled >= 100)
        {
            return 0;
        }

        return scaled >= 10 ? 1 : 2;
    }
}
