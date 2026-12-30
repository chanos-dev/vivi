using Vivi.Core.Music;
using Vivi.Core.Quiz;

namespace Vivi.Core.Tests.Quiz;

public class EarRoundTests
{
    private static readonly QuizRange AString = new()
    {
        Strings = [EViolinString.A],
        MinPosition = 1,
        MaxPosition = 3,
    };

    private static EarRound Create(QuizRange range, bool endless = false, int seed = 1) => new(
        range.BuildPool(),
        pitch => Fingerboard.GetFingerings(pitch, range.MinPosition, range.MaxPosition).Where(range.Covers).ToArray(),
        endless,
        new Random(seed));

    [Fact]
    public void Choices_CoverOnlyTheRange()
    {
        var round = Create(AString);

        // A현 1~3포지션(임시표 없음): A B C♯… 가 아니라 기본 자리의 음만. 소리 7개를 넘지 않는다.
        Assert.InRange(round.Choices.Count, 2, 7);
        Assert.Contains(round.Choices, c => c.Matches(Pitch.Parse("A4")));
    }

    [Fact]
    public void EveryQuestion_HasAFingeringInRangeThatPlaysIt()
    {
        var round = Create(AString);

        while (!round.IsFinished)
        {
            Assert.True(Fingerboard.CanPlay(round.CurrentFingering, round.Current));
            Assert.True(AString.Covers(round.CurrentFingering));
            Assert.Equal(Pitch.Parse("A4"), round.Reference);
            round.Record(true);
        }

        Assert.Equal(QuizRound.DefaultLength, round.Round.Answers.Count);
    }

    [Fact]
    public void Reference_IsTheOpenStringOfTheQuestionFingering()
    {
        var round = Create(QuizRange.Default, seed: 7);

        while (!round.IsFinished)
        {
            Assert.Equal(round.CurrentFingering.String.OpenPitch(), round.Reference);
            round.Record(false);
        }
    }

    [Fact]
    public void IsCorrect_AcceptsTheChoiceWithTheSameSound()
    {
        var round = Create(AString);
        var right = Assert.Single(round.Choices, c => c.Matches(round.Current));

        Assert.True(round.IsCorrect(right));
        Assert.All(round.Choices.Where(c => c != right), c => Assert.False(round.IsCorrect(c)));
    }

    [Fact]
    public void Record_CountsLikeAQuizRound()
    {
        var round = Create(AString);

        round.Record(true);
        round.Record(false);

        Assert.Equal(1, round.Round.CorrectCount);
        Assert.Equal(2, round.Round.Index);
    }

    [Fact]
    public void Endless_RunsUntilFinish()
    {
        var round = Create(AString, endless: true);

        for (var i = 0; i < 25; i++)
        {
            round.Record(true);
        }

        Assert.False(round.IsFinished);
        round.Finish();
        Assert.True(round.IsFinished);
    }
}
