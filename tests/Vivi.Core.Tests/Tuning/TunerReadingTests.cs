using Vivi.Core.Music;
using Vivi.Core.Tuning;

namespace Vivi.Core.Tests.Tuning;

public class TunerReadingTests
{
    private static readonly ConcertPitch A440 = ConcertPitch.Default;

    [Theory]
    [InlineData(440.0, "A4", ETunerState.InTune)]
    [InlineData(437.0, "A4", ETunerState.Low)]   // 약 −11.8센트
    [InlineData(443.0, "A4", ETunerState.High)]  // 약 +11.8센트
    [InlineData(196.0, "G3", ETunerState.InTune)]
    [InlineData(660.0, "E5", ETunerState.InTune)] // +1.9센트
    public void Nearest_PicksClosestNote(double hz, string expected, ETunerState state)
    {
        var reading = TunerReading.Nearest(hz, A440, toleranceCents: 10);

        Assert.Equal(expected, reading.Target.ToString());
        Assert.Equal(state, reading.State);
        Assert.InRange(reading.Cents, -50, 50);
    }

    [Fact]
    public void Nearest_FollowsConcertPitch()
    {
        var reading = TunerReading.Nearest(443, new ConcertPitch(443), toleranceCents: 2);

        Assert.Equal("A4", reading.Target.ToString());
        Assert.Equal(0, reading.Cents, 6);
        Assert.Equal(443, reading.TargetHz, 6);
        Assert.Equal(ETunerState.InTune, reading.State);
    }

    [Theory]
    [InlineData(10, ETunerState.InTune)]
    [InlineData(5, ETunerState.High)]
    [InlineData(2, ETunerState.High)]
    public void Tolerance_DecidesInTune(int tolerance, ETunerState expected)
    {
        // 442 Hz는 A4보다 약 7.9센트 높다.
        Assert.Equal(expected, TunerReading.Nearest(442, A440, tolerance).State);
    }

    [Fact]
    public void ForString_ComparesWithTheOpenStringEvenWhenFarOff()
    {
        // A현이 한 음 가까이 풀려 G♯4 근처 소리가 날 때: 자동은 G♯4가 정확하다고 하지만, 현 고정은 A4보다 많이 낮다고 한다.
        var hz = A440.FrequencyOf(Pitch.Parse("G#4"));

        Assert.Equal(ETunerState.InTune, TunerReading.Nearest(hz, A440, 10).State);

        var reading = TunerReading.ForString(hz, EViolinString.A, A440, 10);
        Assert.Equal("A4", reading.Target.ToString());
        Assert.Equal(-100, reading.Cents, 6);
        Assert.Equal(ETunerState.Low, reading.State);
        Assert.Equal(100, reading.DisplayCents);
    }

    [Fact]
    public void DisplayCents_IsNeverZeroOutsideTheTolerance()
    {
        var reading = TunerReading.For(440.1, Pitch.Parse("A4"), A440, toleranceCents: 0);

        Assert.Equal(ETunerState.High, reading.State);
        Assert.Equal(1, reading.DisplayCents);
    }

    [Theory]
    [InlineData(2.4, 2, 3)]    // 구간(±2) 밖인데 "2센트"로 보이면 안 된다
    [InlineData(-2.4, 2, 3)]
    [InlineData(1.6, 2, 2)]    // 구간 안은 반올림
    [InlineData(10.2, 10, 11)]
    [InlineData(-18.3, 10, 18)]  // 구간에서 먼 값은 그냥 반올림
    [InlineData(-18.6, 10, 19)]
    public void DisplayCents_NeverShowsAnOutOfZoneValueAsInsideTheZone(double cents, int tolerance, int expected)
    {
        var reading = TunerReading.For(440 * Math.Pow(2, cents / 1200), Pitch.Parse("A4"), A440, tolerance);

        Assert.Equal(expected, reading.DisplayCents);
    }

    [Theory]
    [InlineData(190, EViolinString.G)]
    [InlineData(300, EViolinString.D)]
    [InlineData(437, EViolinString.A)]
    [InlineData(700, EViolinString.E)]
    public void NearestString_PicksClosestOpenString(double hz, EViolinString expected)
    {
        Assert.Equal(expected, TunerReading.NearestString(hz, A440));
    }

    [Fact]
    public void Tolerance_OptionsAndNormalize()
    {
        Assert.Equal([10, 5, 2], TunerTolerance.Options);
        Assert.Equal(10, TunerTolerance.DefaultCents);
        Assert.Equal(5, TunerTolerance.Normalize(5));
        Assert.Equal(10, TunerTolerance.Normalize(0));
        Assert.Equal(10, TunerTolerance.Normalize(7));
    }
}
