using Vivi.Core.Music;
using Vivi.Core.Quiz;

namespace Vivi.Core.Tests.Quiz;

public class QuizJudgeTests
{
    [Fact]
    public void NoteName_MustMatchWrittenSpelling()
    {
        var cSharp = Pitch.Parse("C#5");

        Assert.True(QuizJudge.IsCorrectNoteName(cSharp, ENoteLetter.C, EAccidental.Sharp));
        Assert.False(QuizJudge.IsCorrectNoteName(cSharp, ENoteLetter.C, EAccidental.Natural));
        Assert.False(QuizJudge.IsCorrectNoteName(cSharp, ENoteLetter.D, EAccidental.Flat));  // 같은 소리지만 다른 표기
    }

    [Fact]
    public void NoteName_IgnoresOctave()
    {
        Assert.True(QuizJudge.IsCorrectNoteName(Pitch.Parse("A5"), ENoteLetter.A, EAccidental.Natural));
    }

    [Fact]
    public void Fingering_AcceptsAnyValidFingering()
    {
        var a4 = Pitch.Parse("A4");

        Assert.True(QuizJudge.IsCorrectFingering(a4, Fingering.Open(EViolinString.A)));
        Assert.True(QuizJudge.IsCorrectFingering(a4, new Fingering(EViolinString.D, Position.First, 4)));
        Assert.False(QuizJudge.IsCorrectFingering(a4, new Fingering(EViolinString.D, Position.First, 3)));
    }
}
