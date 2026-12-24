using Vivi.Core.Practice;

namespace Vivi.Core.Tests.Practice;

public class LongToneHoldTests
{
    private static TimeSpan Ms(int ms) => TimeSpan.FromMilliseconds(ms);

    /// <summary>from부터 to까지 80ms 간격으로 같은 값을 넣는다(양 끝 포함).</summary>
    private static void Feed(LongToneHold hold, int fromMs, int toMs, bool inTune)
    {
        for (var t = fromMs; t <= toMs; t += 80)
        {
            hold.Update(Ms(t), inTune);
        }

        hold.Update(Ms(toMs), inTune);
    }

    [Fact]
    public void Starts_waiting_with_nothing_held()
    {
        var hold = new LongToneHold();

        Assert.Equal(ELongToneState.Waiting, hold.State);
        Assert.Equal(TimeSpan.Zero, hold.Held);
        Assert.Equal(0, hold.Restarts);
    }

    [Fact]
    public void Passes_after_three_seconds_in_tune()
    {
        var hold = new LongToneHold();

        Feed(hold, 1000, 3900, inTune: true);
        Assert.Equal(ELongToneState.Holding, hold.State);
        Assert.Equal(Ms(2900), hold.Held);

        hold.Update(Ms(4000), true);
        Assert.Equal(ELongToneState.Passed, hold.State);
        Assert.Equal(hold.Duration, hold.Held);
    }

    [Fact]
    public void Leaving_the_zone_starts_the_count_again()
    {
        var hold = new LongToneHold();

        Feed(hold, 0, 2000, inTune: true);
        Feed(hold, 2080, 2400, inTune: false);

        Assert.Equal(ELongToneState.Waiting, hold.State);
        Assert.Equal(TimeSpan.Zero, hold.Held);
        Assert.Equal(1, hold.Restarts);

        // 다시 들어오면 0부터 3초를 새로 채워야 한다.
        Feed(hold, 2480, 5400, inTune: true);
        Assert.Equal(ELongToneState.Holding, hold.State);
        hold.Update(Ms(5480), true);
        Assert.Equal(ELongToneState.Passed, hold.State);
    }

    [Fact]
    public void A_brief_glitch_within_the_grace_period_does_not_restart()
    {
        var hold = new LongToneHold();

        Feed(hold, 0, 1000, inTune: true);
        hold.Update(Ms(1080), false);
        hold.Update(Ms(1160), false);
        Assert.Equal(ELongToneState.Holding, hold.State);
        Assert.Equal(Ms(1000), hold.Held);

        Feed(hold, 1240, 3000, inTune: true);
        Assert.Equal(ELongToneState.Passed, hold.State);
        Assert.Equal(0, hold.Restarts);
    }

    [Fact]
    public void A_very_short_touch_is_not_counted_as_a_restart()
    {
        var hold = new LongToneHold();

        Feed(hold, 0, 240, inTune: true);
        Feed(hold, 320, 800, inTune: false);

        Assert.Equal(ELongToneState.Waiting, hold.State);
        Assert.Equal(0, hold.Restarts);
    }

    [Fact]
    public void Nothing_changes_after_passing()
    {
        var hold = new LongToneHold();
        Feed(hold, 0, 3000, inTune: true);

        Feed(hold, 3080, 5000, inTune: false);

        Assert.Equal(ELongToneState.Passed, hold.State);
        Assert.Equal(hold.Duration, hold.Held);
        Assert.Equal(0, hold.Restarts);
    }

    [Fact]
    public void Silence_before_any_sound_stays_waiting()
    {
        var hold = new LongToneHold();

        Feed(hold, 0, 2000, inTune: false);

        Assert.Equal(ELongToneState.Waiting, hold.State);
        Assert.Equal(0, hold.Restarts);
    }

    [Fact]
    public void Rejects_a_non_positive_duration()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LongToneHold(TimeSpan.Zero));
    }
}
