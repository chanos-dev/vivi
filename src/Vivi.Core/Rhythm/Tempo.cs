namespace Vivi.Core.Rhythm;

/// <summary>
/// 메트로놈의 빠르기(BPM, 1분에 울리는 박 수). 기계식 메트로놈과 같은 40~208을 다룬다.
/// </summary>
public static class Tempo
{
    public const int MinBpm = 40;
    public const int MaxBpm = 208;
    public const int DefaultBpm = 80;

    public static int Clamp(int bpm) => Math.Clamp(bpm, MinBpm, MaxBpm);

    /// <summary>박 사이의 간격.</summary>
    public static TimeSpan BeatInterval(int bpm) => TimeSpan.FromMinutes(1.0 / Clamp(bpm));

    /// <summary>그 빠르기에 해당하는 빠르기말(기계식 메트로놈의 눈금 기준).</summary>
    public static ETempoMarking MarkingOf(int bpm) => Clamp(bpm) switch
    {
        < 60 => ETempoMarking.Largo,
        < 66 => ETempoMarking.Larghetto,
        < 76 => ETempoMarking.Adagio,
        < 108 => ETempoMarking.Andante,
        < 120 => ETempoMarking.Moderato,
        < 168 => ETempoMarking.Allegro,
        _ => ETempoMarking.Presto,
    };
}
