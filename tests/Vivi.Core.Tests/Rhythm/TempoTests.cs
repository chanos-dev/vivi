using Vivi.Core.Rhythm;

namespace Vivi.Core.Tests.Rhythm;

public class TempoTests
{
    [Theory]
    [InlineData(10, 40)]
    [InlineData(40, 40)]
    [InlineData(120, 120)]
    [InlineData(208, 208)]
    [InlineData(500, 208)]
    public void Clamp_keeps_the_tempo_in_range(int bpm, int expected)
    {
        Assert.Equal(expected, Tempo.Clamp(bpm));
    }

    [Theory]
    [InlineData(40, ETempoMarking.Largo)]
    [InlineData(59, ETempoMarking.Largo)]
    [InlineData(60, ETempoMarking.Larghetto)]
    [InlineData(66, ETempoMarking.Adagio)]
    [InlineData(76, ETempoMarking.Andante)]
    [InlineData(80, ETempoMarking.Andante)]
    [InlineData(107, ETempoMarking.Andante)]
    [InlineData(108, ETempoMarking.Moderato)]
    [InlineData(120, ETempoMarking.Allegro)]
    [InlineData(167, ETempoMarking.Allegro)]
    [InlineData(168, ETempoMarking.Presto)]
    [InlineData(208, ETempoMarking.Presto)]
    public void MarkingOf_names_the_tempo(int bpm, ETempoMarking expected)
    {
        Assert.Equal(expected, Tempo.MarkingOf(bpm));
    }

    [Fact]
    public void BeatInterval_is_a_minute_divided_by_the_tempo()
    {
        Assert.Equal(TimeSpan.FromSeconds(1), Tempo.BeatInterval(60));
        Assert.Equal(TimeSpan.FromSeconds(0.5), Tempo.BeatInterval(120));
    }
}
