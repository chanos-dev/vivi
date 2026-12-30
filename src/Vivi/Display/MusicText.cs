using Vivi.Core.Music;
using Vivi.Core.Rhythm;

namespace Vivi.Display;

/// <summary>음악 도메인 값을 화면용 한국어 문구로 바꾼다.</summary>
public static class MusicText
{
    public static string PositionName(Position position) => UiText.Current.PositionName(position.Number);

    public static string StringName(EViolinString violinString) => UiText.Current.StringName(violinString);

    public static string FingerName(int finger) => UiText.Current.FingerName(finger);

    /// <summary>예: "A현 개방", "D현 · 3포지션 · 4번".</summary>
    public static string FingeringText(Fingering fingering) =>
        fingering.IsOpenString
            ? UiText.Current.OpenString(fingering.String)
            : $"{StringName(fingering.String)} · {PositionName(fingering.Position!.Value)} · {FingerName(fingering.Finger)}";

    /// <summary>어느 현, 몇 포지션인지만(손가락 번호 없이). 예: "E현 개방", "A현 · 1포지션".</summary>
    public static string FingeringPlace(Fingering fingering) =>
        fingering.IsOpenString
            ? UiText.Current.OpenString(fingering.String)
            : $"{StringName(fingering.String)} · {PositionName(fingering.Position!.Value)}";

    /// <summary>빠르기말과 뜻. 예: "Andante · 느긋한 걸음 빠르기".</summary>
    public static string TempoName(ETempoMarking marking) => UiText.Current.TempoName(marking);

    /// <summary>예: "D장조", "B♭장조". 조표가 없으면 "C장조".</summary>
    public static string KeyName(KeySignature key)
    {
        var (letter, accidental) = key.MajorTonic;
        return $"{letter}{accidental.Symbol()}{UiText.Current.MajorSuffix}";
    }

    /// <summary>예: "샤프 2개", "플랫 3개", "조표 없음".</summary>
    public static string KeyDescription(KeySignature key) => key.Kind switch
    {
        EAccidental.Sharp => UiText.Current.Sharps(key.Count),
        EAccidental.Flat => UiText.Current.Flats(key.Count),
        _ => UiText.Current.NoKeySignature,
    };

    /// <summary>CSS 톤 키: "g", "d", "a", "e".</summary>
    public static string ToneKey(EViolinString violinString) => violinString.ToString().ToLowerInvariant();
}
