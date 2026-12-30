using System.Text.Json.Serialization;
using Vivi.Core.Music;
using Vivi.Core.Quiz;
using Vivi.Core.Rhythm;
using Vivi.Core.Tuning;

namespace Vivi.Services;

/// <summary>
/// 사용자 설정. localStorage에 JSON으로 저장된다.
/// </summary>
public sealed record AppSettings
{
    public double A4Hz { get; init; } = ConcertPitch.DefaultHz;

    /// <summary>화면 언어. null이면 기기 언어를 따른다.</summary>
    public EAppLanguage? Language { get; init; }

    /// <summary>음 읽기 퀴즈의 출제 범위.</summary>
    public QuizRange NoteReadingRange { get; init; } = QuizRange.Default;

    /// <summary>운지 퀴즈의 출제 범위.</summary>
    public QuizRange FingeringRange { get; init; } = QuizRange.Default;

    /// <summary>롱톤 판정의 출제 범위.</summary>
    public QuizRange LongToneRange { get; init; } = QuizRange.Default;

    /// <summary>음감 훈련의 출제 범위.</summary>
    public QuizRange EarTrainingRange { get; init; } = QuizRange.Default;

    /// <summary>음감 훈련에서 기준음(문제 음을 짚는 현의 개방현) 듣기 버튼을 보여 줄지.</summary>
    public bool EarReference { get; init; } = true;

    /// <summary>튜너의 정확 구간(±센트). 쓰기 전에 <see cref="TunerTolerance.Normalize"/>.</summary>
    public int TunerToleranceCents { get; init; } = TunerTolerance.DefaultCents;

    /// <summary>퀴즈를 무한 모드(그만할 때까지 계속)로 할지. 음 읽기, 운지 퀴즈, 롱톤 판정, 음감 훈련이 함께 쓴다.</summary>
    public bool QuizEndless { get; init; }

    /// <summary>지판 지도에서 고른 조표(<see cref="KeySignature.Fifths"/>). 0이면 조표 없음.</summary>
    public int FingerboardKeyFifths { get; init; }

    /// <summary>지판 지도에서 자리를 누르면 그 음을 소리로 들려줄지.</summary>
    public bool FingerboardSound { get; init; } = true;

    /// <summary>메트로놈의 빠르기(BPM). 쓰기 전에 <see cref="Tempo.Clamp"/>.</summary>
    public int MetronomeBpm { get; init; } = Tempo.DefaultBpm;

    /// <summary>메트로놈의 박자(<see cref="TimeSignature.Key"/>). 쓰기 전에 <see cref="TimeSignature.FromKey"/>.</summary>
    public string MetronomeSignature { get; init; } = TimeSignature.Default.Key;

    /// <summary>메트로놈이 첫 박을 더 높은 소리로 낼지.</summary>
    public bool MetronomeAccent { get; init; } = true;

    [JsonIgnore]
    public KeySignature FingerboardKey =>
        KeySignature.IsValid(FingerboardKeyFifths) ? new KeySignature(FingerboardKeyFifths) : KeySignature.None;

    public ConcertPitch ConcertPitch =>
        ConcertPitch.IsValid(A4Hz) ? new ConcertPitch(A4Hz) : ConcertPitch.Default;
}
