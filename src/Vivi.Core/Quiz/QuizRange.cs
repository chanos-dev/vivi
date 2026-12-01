using Vivi.Core.Music;

namespace Vivi.Core.Quiz;

/// <summary>
/// 퀴즈에 나올 음의 범위: 어느 현의, 몇 포지션부터 몇 포지션까지, 임시표(♯·♭)를 포함하는지.
/// </summary>
/// <remarks>설정에 JSON으로 저장되므로 단순한 속성만 둔다. 쓰기 전에 <see cref="Normalize"/>로 정리한다.</remarks>
public sealed record QuizRange
{
    public IReadOnlyList<EViolinString> Strings { get; init; } = EViolinStringExtensions.All;

    public int MinPosition { get; init; } = Position.MinNumber;

    public int MaxPosition { get; init; } = Position.MinNumber;

    public bool IncludeAccidentals { get; init; }

    /// <summary>네 현 모두, 1포지션, 임시표 없음.</summary>
    public static QuizRange Default { get; } = new();

    /// <summary>범위의 포지션들. 저장 대상이 아니라서 속성이 아닌 메서드로 둔다.</summary>
    public IReadOnlyList<Position> GetPositions() =>
        Enumerable.Range(MinPosition, MaxPosition - MinPosition + 1).Select(n => new Position(n)).ToArray();

    /// <summary>
    /// 잘못 저장된 값을 바로잡는다: 현은 최소 하나이고 G·D·A·E 순서, 포지션은 1~<see cref="Position.MaxNumber"/> 안에서 낮은 쪽이 먼저.
    /// </summary>
    public QuizRange Normalize()
    {
        var strings = EViolinStringExtensions.All.Where(s => Strings?.Contains(s) == true).ToArray();
        var min = Math.Clamp(MinPosition, Position.MinNumber, Position.MaxNumber);
        var max = Math.Clamp(MaxPosition, Position.MinNumber, Position.MaxNumber);

        return this with
        {
            Strings = strings.Length > 0 ? strings : EViolinStringExtensions.All,
            MinPosition = Math.Min(min, max),
            MaxPosition = Math.Max(min, max),
        };
    }

    /// <summary>이 범위의 운지로 낼 수 있는가(고른 현, 고른 포지션, 1포지션을 포함하면 개방현).</summary>
    public bool Covers(Fingering fingering) =>
        Strings.Contains(fingering.String) &&
        (fingering.IsOpenString
            ? MinPosition == Position.MinNumber
            : fingering.Position!.Value.Number >= MinPosition && fingering.Position.Value.Number <= MaxPosition);

    /// <summary>이 범위에서 문제로 낼 수 있는 음. 낮은 음부터, 같은 소리라도 표기가 다르면 따로 센다.</summary>
    /// <remarks>
    /// 각 현·포지션에서 손가락이 짚는 기본 자리의 음을 모은다. 임시표를 포함하면 낮게·높게 짚는 자리의 음도 넣는다.
    /// 1포지션을 포함하면 개방현도 넣는다. 범위 안의 운지(<see cref="Fingerboard.GetFingerings"/>)가 없는 표기는 뺀다.
    /// </remarks>
    public IReadOnlyList<Pitch> BuildPool()
    {
        var range = Normalize();
        var pitches = new SortedSet<Pitch>();

        foreach (var violinString in range.Strings)
        {
            if (range.MinPosition == Position.MinNumber)
            {
                pitches.Add(violinString.OpenPitch());
            }

            foreach (var position in range.GetPositions())
            {
                foreach (var placement in Fingerboard.GetPlacements(violinString, position))
                {
                    if (placement.IsPrimary || range.IncludeAccidentals)
                    {
                        pitches.Add(placement.Pitch);
                    }
                }
            }
        }

        return pitches
            .Where(p => Fingerboard.GetFingerings(p, range.MinPosition, range.MaxPosition).Any(range.Covers))
            .ToArray();
    }
}
