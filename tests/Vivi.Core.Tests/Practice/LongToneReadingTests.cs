using Vivi.Core.Music;
using Vivi.Core.Practice;

namespace Vivi.Core.Tests.Practice;

public class LongToneReadingTests
{
    private static readonly ConcertPitch A440 = ConcertPitch.Default;

    [Fact]
    public void The_target_frequency_is_in_tune()
    {
        var target = Pitch.Parse("F#4");

        var reading = LongToneReading.For(A440.FrequencyOf(target), target, A440, 10);

        Assert.True(reading.InTune);
        Assert.True(reading.IsTargetNote);
        Assert.Equal(target, reading.Heard);
        Assert.Equal(0, reading.Cents, 3);
    }

    [Theory]
    [InlineData(-18, false)]
    [InlineData(-9.9, true)]
    [InlineData(9.9, true)]
    [InlineData(11, false)]
    public void Tolerance_decides_in_tune(double cents, bool expected)
    {
        var target = Pitch.Parse("A4");
        var hz = 440 * Math.Pow(2, cents / 1200);

        var reading = LongToneReading.For(hz, target, A440, 10);

        Assert.Equal(expected, reading.InTune);
        Assert.True(reading.IsTargetNote);
        Assert.Equal(cents, reading.Cents, 3);
    }

    [Fact]
    public void A_neighbouring_note_is_reported_with_its_distance()
    {
        var target = Pitch.Parse("F#4");

        var reading = LongToneReading.For(A440.FrequencyOf(Pitch.Parse("G4")), target, A440, 10);

        Assert.False(reading.InTune);
        Assert.Equal(1, reading.SemitonesOff);
        Assert.Equal(392.0, reading.Hz, 1);
        Assert.Equal(370.0, reading.TargetHz, 1);
        Assert.Equal(Pitch.Parse("G4"), reading.Heard);
        Assert.Equal(100, reading.Cents, 3);
    }

    [Fact]
    public void The_same_note_in_another_octave_is_a_different_note()
    {
        var target = Pitch.Parse("A4");

        var reading = LongToneReading.For(880, target, A440, 10);

        Assert.False(reading.InTune);
        Assert.Equal(12, reading.SemitonesOff);
        Assert.Equal(Pitch.Parse("A5"), reading.Heard);
    }

    [Fact]
    public void A_flat_target_names_the_heard_note_with_flats()
    {
        var target = Pitch.Parse("Bb4");

        var same = LongToneReading.For(A440.FrequencyOf(target), target, A440, 10);
        var lower = LongToneReading.For(A440.FrequencyOf(Pitch.Parse("Ab4")), target, A440, 10);

        Assert.Equal(target, same.Heard);
        Assert.Equal(Pitch.Parse("Ab4"), lower.Heard);
        Assert.Equal(-2, lower.SemitonesOff);
    }

    [Fact]
    public void Follows_the_concert_pitch()
    {
        var a442 = new ConcertPitch(442);

        var reading = LongToneReading.For(442, Pitch.Parse("A4"), a442, 2);

        Assert.True(reading.InTune);
    }
}
