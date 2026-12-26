using Vivi.Core.Rhythm;

namespace Vivi.Core.Tests.Rhythm;

public class TimeSignatureTests
{
    private const EBeatAccent S = EBeatAccent.Strong;
    private const EBeatAccent M = EBeatAccent.Medium;
    private const EBeatAccent N = EBeatAccent.Normal;

    [Fact]
    public void Options_are_the_five_signatures()
    {
        Assert.Equal(["1/4", "2/4", "3/4", "4/4", "6/8"], TimeSignature.Options.Select(o => o.Key));
    }

    [Theory]
    [InlineData("1/4", 1, 4)]
    [InlineData("3/4", 3, 4)]
    [InlineData("6/8", 6, 8)]
    [InlineData("5/4", 4, 4)]
    [InlineData("", 4, 4)]
    [InlineData(null, 4, 4)]
    public void FromKey_falls_back_to_four_four(string? key, int beats, int unit)
    {
        Assert.Equal(new TimeSignature(beats, unit), TimeSignature.FromKey(key));
    }

    [Fact]
    public void The_first_beat_is_strong()
    {
        Assert.Equal([S, N, N, N], new TimeSignature(4, 4).Pattern(accentFirst: true));
        Assert.Equal([S, N, N], new TimeSignature(3, 4).Pattern(accentFirst: true));
    }

    [Fact]
    public void One_four_has_no_accent()
    {
        var oneFour = new TimeSignature(1, 4);

        Assert.False(oneFour.HasAccent);
        Assert.Equal([N], oneFour.Pattern(accentFirst: true));
        Assert.True(new TimeSignature(2, 4).HasAccent);
    }

    [Fact]
    public void Six_eight_is_grouped_in_threes()
    {
        Assert.Equal([S, N, N, M, N, N], new TimeSignature(6, 8).Pattern(accentFirst: true));
    }

    [Fact]
    public void Without_the_accent_every_beat_is_the_same()
    {
        Assert.Equal([N, N, N, N], new TimeSignature(4, 4).Pattern(accentFirst: false));
        Assert.Equal([N, N, N, N, N, N], new TimeSignature(6, 8).Pattern(accentFirst: false));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void AccentOf_rejects_a_beat_outside_the_bar(int beat)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TimeSignature(4, 4).AccentOf(beat, true));
    }
}
