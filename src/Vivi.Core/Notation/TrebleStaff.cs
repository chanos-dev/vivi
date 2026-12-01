using Vivi.Core.Music;

namespace Vivi.Core.Notation;

/// <summary>
/// 높은음자리표 오선보에서 음이 놓이는 자리를 계산한다.
/// </summary>
/// <remarks>
/// 자리(step)는 맨 아래 줄(E4)을 0으로 하고, 칸과 줄을 하나씩 올라갈 때마다 1씩 커진다.
/// 짝수는 줄 위, 홀수는 칸이다. 다섯 줄은 0, 2, 4, 6, 8(F5)이다.
/// </remarks>
public static class TrebleStaff
{
    public const int BottomLineStep = 0;
    public const int TopLineStep = 8;

    /// <summary>높은음자리표가 감싸는 줄(G4)의 자리.</summary>
    public const int ClefLineStep = 2;

    public static Pitch BottomLine { get; } = new(ENoteLetter.E, 4);

    /// <summary>오선 다섯 줄의 자리. 아래 줄부터.</summary>
    public static IReadOnlyList<int> LineSteps { get; } = [0, 2, 4, 6, 8];

    /// <summary>음의 자리. 임시표는 자리에 영향을 주지 않는다(C♯4와 C4는 같은 자리).</summary>
    public static int StepOf(Pitch pitch) => pitch.DiatonicIndex - BottomLine.DiatonicIndex;

    public static bool IsOnLine(int step) => step % 2 == 0;

    /// <summary>
    /// 이 자리의 음에 필요한 덧줄의 자리. 오선에 가까운 것부터.
    /// 예: C4(−2)는 [−2], A3(−4)는 [−2, −4], B5(9)는 없음, C6(12)는 [10, 12].
    /// </summary>
    public static IReadOnlyList<int> LedgerLineSteps(int step)
    {
        var result = new List<int>();
        for (var s = BottomLineStep - 2; s >= step; s -= 2)
        {
            result.Add(s);
        }

        for (var s = TopLineStep + 2; s <= step; s += 2)
        {
            result.Add(s);
        }

        return result;
    }
}
