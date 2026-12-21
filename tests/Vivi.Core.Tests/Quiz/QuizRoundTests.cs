using Vivi.Core.Music;
using Vivi.Core.Quiz;

namespace Vivi.Core.Tests.Quiz;

public class QuizRoundTests
{
    private static readonly Pitch[] ThreeNotes = [Pitch.Parse("A4"), Pitch.Parse("B4"), Pitch.Parse("C5")];

    [Fact]
    public void Questions_CoverPoolBeforeRepeating()
    {
        var round = new QuizRound(ThreeNotes, length: 3, new Random(1));

        Assert.Equal(ThreeNotes.Order(), round.Questions.Order());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Questions_NeverRepeatBackToBack(int seed)
    {
        var round = new QuizRound(ThreeNotes, length: 30, new Random(seed));

        for (var i = 1; i < round.Questions.Count; i++)
        {
            Assert.NotEqual(round.Questions[i - 1], round.Questions[i]);
        }
    }

    [Fact]
    public void SingleNotePool_RepeatsThatNote()
    {
        var round = new QuizRound([Pitch.Parse("A4")], length: 4);

        Assert.All(round.Questions, p => Assert.Equal("A4", p.ToString()));
    }

    [Fact]
    public void Record_TracksScoreStreakAndMissed()
    {
        var round = new QuizRound(ThreeNotes, length: 5, new Random(2));
        var results = new[] { true, true, false, true, false };
        var expectedMissed = new[] { round.Questions[2], round.Questions[4] }.Distinct();

        foreach (var result in results)
        {
            round.Record(result);
        }

        Assert.True(round.IsFinished);
        Assert.Equal(3, round.CorrectCount);
        Assert.Equal(0, round.Streak);
        Assert.Equal(2, round.BestStreak);
        Assert.Equal(expectedMissed, round.Missed);
        Assert.Throws<InvalidOperationException>(() => round.Record(true));
        Assert.Throws<InvalidOperationException>(() => round.Current);
    }

    [Theory]
    [InlineData(10, 3)]
    [InlineData(9, 3)]
    [InlineData(8, 2)]
    [InlineData(7, 2)]
    [InlineData(6, 1)]
    [InlineData(5, 1)]
    [InlineData(4, 0)]
    [InlineData(0, 0)]
    public void StarsFor_TenQuestions(int correct, int expected)
    {
        Assert.Equal(expected, QuizRound.StarsFor(correct, 10));
    }

    [Fact]
    public void EmptyPool_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuizRound([]));
    }

    [Fact]
    public void Endless_KeepsGoingUntilFinished()
    {
        var round = QuizRound.Endless(ThreeNotes, new Random(3));
        Assert.True(round.IsEndless);
        Assert.Null(round.Length);

        var asked = new List<Pitch>();
        for (var i = 0; i < 50; i++)
        {
            Assert.False(round.IsFinished);
            asked.Add(round.Current);
            round.Record(isCorrect: i % 5 != 0);
        }

        // 같은 음이 연달아 나오지 않고, 세 문제마다 모든 음이 한 번씩 나온다.
        for (var i = 1; i < asked.Count; i++)
        {
            Assert.NotEqual(asked[i - 1], asked[i]);
        }

        Assert.Equal(ThreeNotes.Order(), asked.Take(3).Order());

        round.Finish();
        Assert.True(round.IsFinished);
        Assert.Equal(50, round.Answers.Count);
        Assert.Equal(40, round.CorrectCount);
        Assert.Equal(2, round.Stars); // 80%
        Assert.Throws<InvalidOperationException>(() => round.Record(true));
    }

    [Fact]
    public void Endless_FinishedWithoutAnswers_HasNoStars()
    {
        var round = QuizRound.Endless(ThreeNotes);
        round.Finish();

        Assert.True(round.IsFinished);
        Assert.Empty(round.Answers);
        Assert.Equal(0, round.Stars);
    }

    [Fact]
    public void FixedLength_IsNotEndless()
    {
        var round = new QuizRound(ThreeNotes, length: 2);
        Assert.False(round.IsEndless);
        Assert.Equal(2, round.Length);
        round.Record(true);
        Assert.False(round.IsFinished);
        round.Record(true);
        Assert.True(round.IsFinished);
    }
}
