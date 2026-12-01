namespace Vivi.Display;

/// <summary>퀴즈 문제의 답 상태. 화면 색과 문구를 고를 때 쓴다.</summary>
public enum EAnswerState
{
    Unanswered = 0,
    Correct = 1,
    Wrong = 2,
}

public static class EAnswerStateExtensions
{
    /// <summary>CSS 클래스: 답하기 전에는 null.</summary>
    public static string? CssClass(this EAnswerState state) => state switch
    {
        EAnswerState.Correct => "correct",
        EAnswerState.Wrong => "wrong",
        _ => null,
    };
}
