using Vivi.Core.Music;
using Vivi.Core.Quiz;

namespace Vivi.Core.Tests.Quiz;

public class QuizRangeTests
{
    [Fact]
    public void DefaultPool_IsFirstPositionNaturalsFromG3ToB5()
    {
        var pool = QuizRange.Default.BuildPool();

        Assert.Equal("G3", pool[0].ToString());
        Assert.Equal("B5", pool[^1].ToString());
        Assert.All(pool, p => Assert.Equal(EAccidental.Natural, p.Accidental));

        // G3부터 B5까지의 모든 내추럴 음(17개)
        Assert.Equal(17, pool.Count);
    }

    [Fact]
    public void Pool_WithAccidentals_HasBothSpellings()
    {
        var pool = (QuizRange.Default with { IncludeAccidentals = true }).BuildPool().Select(p => p.ToString()).ToList();

        Assert.Contains("C♯5", pool);
        Assert.Contains("D♭5", pool);
        Assert.Contains("A♯4", pool);  // D현 1포지션 높은 4번
        Assert.DoesNotContain("E♯5", pool);
        Assert.DoesNotContain("C♭5", pool);
    }

    [Fact]
    public void Pool_WithoutFirstPosition_HasNoOpenStrings()
    {
        var range = QuizRange.Default with { Strings = [EViolinString.A], MinPosition = 3, MaxPosition = 3 };
        var pool = range.BuildPool().Select(p => p.ToString());

        Assert.Equal(["D5", "E5", "F5", "G5"], pool);
    }

    [Fact]
    public void Pool_DropsRespelledSpotOutsideSelectedStrings()
    {
        // A현 1포지션 높은 4번(E♯5 → F5)은 A현 운지 규칙으로는 F5가 아니므로 A현만 고르면 빠진다.
        var range = QuizRange.Default with { Strings = [EViolinString.A], IncludeAccidentals = true };

        Assert.DoesNotContain(range.BuildPool(), p => p.ToString() == "F5");
    }

    [Fact]
    public void Pool_EveryPitchHasAFingeringInRange()
    {
        var range = new QuizRange { Strings = [EViolinString.D, EViolinString.E], MinPosition = 2, MaxPosition = 5, IncludeAccidentals = true };

        foreach (var pitch in range.BuildPool())
        {
            Assert.Contains(Fingerboard.GetFingerings(pitch), range.Covers);
        }
    }

    [Fact]
    public void Normalize_FixesInvalidValues()
    {
        var range = new QuizRange { Strings = [], MinPosition = 12, MaxPosition = 0 }.Normalize();

        Assert.Equal(EViolinStringExtensions.All, range.Strings);
        Assert.Equal(1, range.MinPosition);
        Assert.Equal(Position.MaxNumber, range.MaxPosition);
    }

    [Fact]
    public void Normalize_OrdersStringsLowToHigh()
    {
        var range = new QuizRange { Strings = [EViolinString.E, EViolinString.G, EViolinString.E] }.Normalize();

        Assert.Equal([EViolinString.G, EViolinString.E], range.Strings);
    }

    [Fact]
    public void Covers_OpenStringOnlyWithFirstPosition()
    {
        var open = Fingering.Open(EViolinString.A);

        Assert.True(QuizRange.Default.Covers(open));
        Assert.False((QuizRange.Default with { MinPosition = 2, MaxPosition = 4 }).Covers(open));
    }
}
