using Vivi.Core.Music;

namespace Vivi.Core.Tuning;

/// <summary>들린 소리 하나를 목표 음과 비교한 결과.</summary>
/// <param name="Hz">들린 주파수.</param>
/// <param name="Target">목표 음.</param>
/// <param name="TargetHz">목표 음의 주파수.</param>
/// <param name="Cents">목표보다 몇 센트 높은지(음수면 낮음).</param>
/// <param name="State">허용 오차로 판정한 상태.</param>
public readonly record struct TunerReading(double Hz, Pitch Target, double TargetHz, double Cents, ETunerState State)
{
    /// <summary>화면에 쓰는 정수 센트(크기). 반올림해서 0이어도 구간 밖이면 1로 올린다.</summary>
    public int DisplayCents => State == ETunerState.InTune
        ? (int)Math.Round(Math.Abs(Cents), MidpointRounding.AwayFromZero)
        : Math.Max(1, (int)Math.Round(Math.Abs(Cents), MidpointRounding.AwayFromZero));

    /// <summary>
    /// 자동: 들린 소리에 가장 가까운 평균율 음이 목표다(편차는 ±50센트 안).
    /// </summary>
    public static TunerReading Nearest(double hz, ConcertPitch concertPitch, int toleranceCents)
    {
        var target = Pitch.FromMidi(concertPitch.NearestMidi(hz));
        return For(hz, target, concertPitch, toleranceCents);
    }

    /// <summary>현 고정: 그 현의 개방현이 목표다. 많이 풀린 줄도 같은 목표와 비교한다.</summary>
    public static TunerReading ForString(double hz, EViolinString violinString, ConcertPitch concertPitch, int toleranceCents) =>
        For(hz, violinString.OpenPitch(), concertPitch, toleranceCents);

    public static TunerReading For(double hz, Pitch target, ConcertPitch concertPitch, int toleranceCents)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(toleranceCents);
        var targetHz = concertPitch.FrequencyOf(target);
        var cents = ConcertPitch.CentsBetween(hz, targetHz);
        var state = Math.Abs(cents) <= toleranceCents
            ? ETunerState.InTune
            : cents < 0 ? ETunerState.Low : ETunerState.High;
        return new TunerReading(hz, target, targetHz, cents, state);
    }

    /// <summary>들린 소리에 가장 가까운 개방현(기준음 듣기의 기본 현을 정할 때 쓴다).</summary>
    public static EViolinString NearestString(double hz, ConcertPitch concertPitch) =>
        EViolinStringExtensions.All.MinBy(s => Math.Abs(concertPitch.CentsFrom(hz, s.OpenPitch())));
}
