using Vivi.Core.Music;
using Vivi.Core.Quiz;

namespace Vivi.Core.Tests.Quiz;

public class EarChoiceTests
{
    private static Pitch[] Pitches(params string[] names) => names.Select(Pitch.Parse).ToArray();

    [Fact]
    public void From_GroupsOctavesIntoOneChoice_InOrderFromC()
    {
        var choices = EarChoice.From(Pitches("A4", "B4", "C5", "D5", "A5"));

        Assert.Equal([0, 2, 9, 11], choices.Select(c => c.Semitone));
        Assert.All(choices, c => Assert.Single(c.Names));
        Assert.Equal((ENoteLetter.A, EAccidental.Natural), choices[2].Names[0]);
    }

    [Fact]
    public void From_PutsSameSoundSpellingsInOneChoice_SharpFirst()
    {
        var choice = Assert.Single(EarChoice.From(Pitches("Db5", "C#5")));

        Assert.Equal(
            [(ENoteLetter.C, EAccidental.Sharp), (ENoteLetter.D, EAccidental.Flat)],
            choice.Names);
    }

    [Fact]
    public void From_ShowsOnlyTheNaturalName_WhenTheSoundHasOne()
    {
        var choice = Assert.Single(EarChoice.From(Pitches("F4", "E#5")));

        Assert.Equal([(ENoteLetter.F, EAccidental.Natural)], choice.Names);
    }

    [Fact]
    public void Matches_IgnoresOctaveAndSpelling()
    {
        var choice = Assert.Single(EarChoice.From(Pitches("C#5")));

        Assert.True(choice.Matches(Pitch.Parse("C#4")));
        Assert.True(choice.Matches(Pitch.Parse("Db6")));
        Assert.False(choice.Matches(Pitch.Parse("C5")));
    }

    [Theory]
    [InlineData("D5", "E5", "E5")]   // 바로 위
    [InlineData("D5", "C5", "C5")]   // 바로 아래
    [InlineData("D5", "B3", "B4")]   // 다른 옥타브의 이름을 골라도 문제 음 근처에서 울린다
    [InlineData("D5", "G#3", "G#5")] // 반 옥타브 차이면 위쪽
    public void SoundNear_PicksTheClosestOctave(string target, string chosen, string expected)
    {
        var choice = Assert.Single(EarChoice.From(Pitches(chosen)));

        Assert.Equal(Pitch.Parse(expected).Midi, choice.SoundNear(Pitch.Parse(target)).Midi);
    }

    [Fact]
    public void EveryPoolPitch_HasExactlyOneMatchingChoice()
    {
        var range = new QuizRange { MinPosition = 1, MaxPosition = 7, IncludeAccidentals = true };
        var pool = range.BuildPool();
        var choices = EarChoice.From(pool);

        Assert.True(choices.Count <= 12);
        Assert.All(pool, pitch => Assert.Single(choices, c => c.Matches(pitch)));
    }
}
