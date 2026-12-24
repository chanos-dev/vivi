using Vivi.Core.Music;

namespace Vivi.Core.Practice;

/// <summary>들린 소리 하나를 롱톤 문제의 목표 음과 비교한 결과.</summary>
/// <param name="Hz">들린 주파수.</param>
/// <param name="TargetHz">목표 음의 주파수.</param>
/// <param name="Heard">들린 소리에 가장 가까운 음. 목표와 같은 높이면 목표의 표기를 그대로 쓴다.</param>
/// <param name="SemitonesOff">들린 음이 목표보다 몇 반음 높은지(음수면 낮음). 0이면 목표 음이다(옥타브까지 같음).</param>
/// <param name="Cents">목표보다 몇 센트 높은지(음수면 낮음).</param>
/// <param name="InTune">목표 음의 정확 구간 안인지.</param>
public readonly record struct LongToneReading(double Hz, double TargetHz, Pitch Heard, int SemitonesOff, double Cents, bool InTune)
{
    /// <summary>목표 음과 같은 음으로 들리는지(정확 구간 밖이어도 가장 가까운 음이 목표다).</summary>
    public bool IsTargetNote => SemitonesOff == 0;

    public static LongToneReading For(double hz, Pitch target, ConcertPitch concertPitch, int toleranceCents)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(toleranceCents);
        var targetHz = concertPitch.FrequencyOf(target);
        var cents = ConcertPitch.CentsBetween(hz, targetHz);
        var off = concertPitch.NearestMidi(hz) - target.Midi;
        var heard = off == 0 ? target : Pitch.FromMidi(target.Midi + off, preferFlat: target.Accidental == EAccidental.Flat);
        return new LongToneReading(hz, targetHz, heard, off, cents, Math.Abs(cents) <= toleranceCents);
    }
}
