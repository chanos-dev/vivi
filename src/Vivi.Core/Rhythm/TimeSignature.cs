namespace Vivi.Core.Rhythm;

/// <summary>
/// 박자. 메트로놈은 한 마디에 <see cref="Beats"/>번 울린다(6/8이면 8분음표마다 여섯 번).
/// </summary>
/// <param name="Beats">한 마디의 박 수(분자).</param>
/// <param name="Unit">한 박의 음표(분모). 4 = 4분음표, 8 = 8분음표.</param>
public readonly record struct TimeSignature(int Beats, int Unit)
{
    public static TimeSignature Default { get; } = new(4, 4);

    /// <summary>고를 수 있는 박자.</summary>
    public static IReadOnlyList<TimeSignature> Options { get; } = [new(1, 4), new(2, 4), new(3, 4), new(4, 4), new(6, 8)];

    /// <summary>저장과 화면 표기에 쓰는 값. 예: "4/4".</summary>
    public string Key => $"{Beats}/{Unit}";

    /// <summary>강박이 따로 있는지. 1/4은 한 마디에 박이 하나라 모든 박이 같다.</summary>
    public bool HasAccent => Beats > 1;

    /// <summary>저장된 값을 박자로 바꾼다. 고를 수 있는 값이 아니면 기본값(4/4).</summary>
    public static TimeSignature FromKey(string? key)
    {
        foreach (var option in Options)
        {
            if (option.Key == key)
            {
                return option;
            }
        }

        return Default;
    }

    /// <summary>
    /// 그 박의 세기. 첫 박 강조를 켜면 첫 박이 강박이고, 8분음표 박자는 셋씩 묶어 묶음의 첫 박을 조금 세게 낸다.
    /// 끄면 모든 박이 같다. 1/4은 켜도 모든 박이 같다.
    /// </summary>
    /// <param name="beat">마디 안에서 몇 번째 박인지(0부터).</param>
    public EBeatAccent AccentOf(int beat, bool accentFirst)
    {
        if (beat < 0 || beat >= Beats)
        {
            throw new ArgumentOutOfRangeException(nameof(beat));
        }

        if (!accentFirst || !HasAccent)
        {
            return EBeatAccent.Normal;
        }

        if (beat == 0)
        {
            return EBeatAccent.Strong;
        }

        return Unit == 8 && beat % 3 == 0 ? EBeatAccent.Medium : EBeatAccent.Normal;
    }

    /// <summary>한 마디의 박마다 세기.</summary>
    public IReadOnlyList<EBeatAccent> Pattern(bool accentFirst)
    {
        var pattern = new EBeatAccent[Beats];
        for (var beat = 0; beat < Beats; beat++)
        {
            pattern[beat] = AccentOf(beat, accentFirst);
        }

        return pattern;
    }
}
