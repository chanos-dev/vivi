using Vivi.Core.Music;

namespace Vivi.Core.Quiz;

/// <summary>
/// 음감 훈련의 답 하나: 옥타브를 뺀 한 소리와 그 소리의 이름들.
/// 같은 소리의 다른 표기(C♯과 D♭)는 귀로 구분할 수 없으므로 답 하나로 묶는다.
/// </summary>
/// <param name="Semitone">C에서 몇 반음 위인지(0~11).</param>
/// <param name="Names">화면에 적을 이름. 내추럴 이름이 있으면 그것만, 없으면 ♯ 이름 다음에 ♭ 이름.</param>
public sealed record EarChoice(int Semitone, IReadOnlyList<(ENoteLetter Letter, EAccidental Accidental)> Names)
{
    /// <summary>옥타브를 뺀 소리. C = 0, B = 11.</summary>
    public static int SemitoneOf(Pitch pitch) => ((pitch.Midi % 12) + 12) % 12;

    /// <summary>이 답이 그 음의 소리와 같은가(옥타브는 묻지 않는다).</summary>
    public bool Matches(Pitch pitch) => SemitoneOf(pitch) == Semitone;

    /// <summary>이 답의 소리 가운데 <paramref name="near"/>에 가장 가까운 음. 정확히 반 옥타브 차이면 위쪽이다.</summary>
    public Pitch SoundNear(Pitch near)
    {
        var up = ((Semitone - SemitoneOf(near)) + 12) % 12;
        return Pitch.FromMidi(near.Midi + (up > 6 ? up - 12 : up));
    }

    /// <summary>출제할 음들에서 답 목록을 만든다. C부터 소리가 높아지는 순서다.</summary>
    public static IReadOnlyList<EarChoice> From(IEnumerable<Pitch> pool) => pool
        .GroupBy(SemitoneOf)
        .OrderBy(g => g.Key)
        .Select(g => new EarChoice(g.Key, NamesOf(g)))
        .ToArray();

    private static (ENoteLetter, EAccidental)[] NamesOf(IEnumerable<Pitch> pitches)
    {
        var names = pitches.Select(p => (p.Letter, p.Accidental)).Distinct().ToArray();
        var naturals = names.Where(n => n.Accidental == EAccidental.Natural).ToArray();
        return naturals.Length > 0
            ? naturals
            : names.OrderByDescending(n => (int)n.Accidental).ThenBy(n => n.Letter).ToArray();
    }
}
