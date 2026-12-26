using Vivi.Core.Music;
using Vivi.Core.Rhythm;

namespace Vivi.Display;

/// <summary>음악 도메인 값을 화면용 한국어 문구로 바꾼다.</summary>
public static class MusicText
{
    public static string PositionName(Position position) => $"{position.Number}포지션";

    public static string StringName(EViolinString violinString) => $"{violinString}현";

    public static string FingerName(int finger) => $"{finger}번";

    /// <summary>예: "A현 개방", "D현 · 3포지션 · 4번".</summary>
    public static string FingeringText(Fingering fingering) =>
        fingering.IsOpenString
            ? $"{StringName(fingering.String)} 개방"
            : $"{StringName(fingering.String)} · {PositionName(fingering.Position!.Value)} · {FingerName(fingering.Finger)}";

    /// <summary>어느 현, 몇 포지션인지만(손가락 번호 없이). 예: "E현 개방", "A현 · 1포지션".</summary>
    public static string FingeringPlace(Fingering fingering) =>
        fingering.IsOpenString
            ? $"{StringName(fingering.String)} 개방"
            : $"{StringName(fingering.String)} · {PositionName(fingering.Position!.Value)}";

    /// <summary>빠르기말과 뜻. 예: "Andante · 느긋한 걸음 빠르기".</summary>
    public static string TempoName(ETempoMarking marking) => marking switch
    {
        ETempoMarking.Largo => "Largo · 아주 느리게",
        ETempoMarking.Larghetto => "Larghetto · 느리게",
        ETempoMarking.Adagio => "Adagio · 느리고 차분하게",
        ETempoMarking.Andante => "Andante · 느긋한 걸음 빠르기",
        ETempoMarking.Moderato => "Moderato · 보통 빠르기",
        ETempoMarking.Allegro => "Allegro · 빠르게",
        _ => "Presto · 아주 빠르게",
    };

    /// <summary>예: "D장조", "B♭장조". 조표가 없으면 "C장조".</summary>
    public static string KeyName(KeySignature key)
    {
        var (letter, accidental) = key.MajorTonic;
        return $"{letter}{accidental.Symbol()}장조";
    }

    /// <summary>예: "샤프 2개", "플랫 3개", "조표 없음".</summary>
    public static string KeyDescription(KeySignature key) => key.Kind switch
    {
        EAccidental.Sharp => $"샤프 {key.Count}개",
        EAccidental.Flat => $"플랫 {key.Count}개",
        _ => "조표 없음",
    };

    /// <summary>CSS 톤 키: "g", "d", "a", "e".</summary>
    public static string ToneKey(EViolinString violinString) => violinString.ToString().ToLowerInvariant();
}
