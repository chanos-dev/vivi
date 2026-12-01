using Vivi.Core.Music;

namespace Vivi.Core.Quiz;

/// <summary>퀴즈 답 판정.</summary>
public static class QuizJudge
{
    /// <summary>
    /// 음 읽기: 글자와 임시표가 오선보에 적힌 그대로여야 정답이다(옥타브는 묻지 않는다).
    /// C♯을 D♭이라고 답하면 같은 소리여도 악보를 잘못 읽은 것이므로 오답이다.
    /// </summary>
    public static bool IsCorrectNoteName(Pitch target, ENoteLetter letter, EAccidental accidental) =>
        target.Letter == letter && target.Accidental == accidental;

    /// <summary>운지: 이 음을 낼 수 있는 운지라면 어느 것이든 정답이다.</summary>
    public static bool IsCorrectFingering(Pitch target, Fingering answer) => Fingerboard.CanPlay(answer, target);
}
