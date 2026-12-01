using Vivi.Core.Music;
using Vivi.Core.Quiz;

namespace Vivi.Services;

/// <summary>
/// 사용자 설정. localStorage에 JSON으로 저장된다.
/// </summary>
public sealed record AppSettings
{
    public double A4Hz { get; init; } = ConcertPitch.DefaultHz;

    /// <summary>음 읽기 퀴즈의 출제 범위.</summary>
    public QuizRange NoteReadingRange { get; init; } = QuizRange.Default;

    /// <summary>운지 퀴즈의 출제 범위.</summary>
    public QuizRange FingeringRange { get; init; } = QuizRange.Default;

    public ConcertPitch ConcertPitch =>
        ConcertPitch.IsValid(A4Hz) ? new ConcertPitch(A4Hz) : ConcertPitch.Default;
}
