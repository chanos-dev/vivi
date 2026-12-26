using Vivi.Core.Rhythm;

namespace Vivi.Core.Tests.Rhythm;

public class TapTempoTests
{
    private static TimeSpan Ms(int ms) => TimeSpan.FromMilliseconds(ms);

    [Fact]
    public void One_tap_gives_no_tempo()
    {
        var tap = new TapTempo();

        Assert.Null(tap.Tap(Ms(0)));
        Assert.Equal(1, tap.Count);
    }

    [Fact]
    public void Two_taps_give_the_tempo_of_their_interval()
    {
        var tap = new TapTempo();
        tap.Tap(Ms(0));

        Assert.Equal(80, tap.Tap(Ms(750)));
    }

    [Fact]
    public void Uneven_taps_are_averaged()
    {
        var tap = new TapTempo();
        tap.Tap(Ms(0));
        tap.Tap(Ms(480));
        tap.Tap(Ms(1020));

        // 간격 480, 540, 480 → 평균 500ms = 120 BPM
        Assert.Equal(120, tap.Tap(Ms(1500)));
    }

    [Fact]
    public void Only_recent_intervals_count()
    {
        var tap = new TapTempo();
        var now = 0;
        for (var i = 0; i < 4; i++)
        {
            tap.Tap(Ms(now));
            now += 1000;
        }

        int? bpm = null;
        for (var i = 0; i < TapTempo.MaxIntervals + 1; i++)
        {
            bpm = tap.Tap(Ms(now));
            now += 500;
        }

        Assert.Equal(120, bpm);
    }

    [Fact]
    public void A_long_pause_starts_over()
    {
        var tap = new TapTempo();
        tap.Tap(Ms(0));
        tap.Tap(Ms(500));

        Assert.Null(tap.Tap(Ms(500 + 2001)));
        Assert.Equal(1, tap.Count);
    }

    [Theory]
    [InlineData(100, 208)]
    [InlineData(1900, 40)]
    public void The_tempo_stays_in_range(int intervalMs, int expected)
    {
        var tap = new TapTempo();
        tap.Tap(Ms(0));

        Assert.Equal(expected, tap.Tap(Ms(intervalMs)));
    }

    [Fact]
    public void Reset_forgets_the_taps()
    {
        var tap = new TapTempo();
        tap.Tap(Ms(0));
        tap.Reset();

        Assert.Null(tap.Tap(Ms(500)));
    }
}
