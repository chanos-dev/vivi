using Vivi.Core.Music;
using Vivi.Core.Practice;

namespace Vivi.Core.Tests.Practice;

public class LongToneSessionTests
{
    private static readonly Pitch[] Pool = [Pitch.Parse("G3"), Pitch.Parse("D4"), Pitch.Parse("A4"), Pitch.Parse("E5")];

    private static TimeSpan Sec(double s) => TimeSpan.FromSeconds(s);

    /// <summary>1포지션에서 그 음을 짚는 운지(개방현 포함).</summary>
    private static IReadOnlyList<Fingering> Fingerings(Pitch pitch) => Fingerboard.GetFingerings(pitch, 1, 1);

    [Fact]
    public void A_fixed_session_ends_after_ten_questions()
    {
        var session = new LongToneSession(Pool, Fingerings, random: new Random(1));

        for (var i = 0; i < 10; i++)
        {
            Assert.False(session.IsFinished);
            Assert.Equal(i, session.Index);
            session.Pass(Sec(4), 0);
        }

        Assert.True(session.IsFinished);
        Assert.Equal(10, session.Length);
        Assert.Equal(10, session.PassedCount);
        Assert.Equal(0, session.SkippedCount);
    }

    [Fact]
    public void Records_the_question_that_was_showing()
    {
        var session = new LongToneSession(Pool, Fingerings, random: new Random(2));
        var first = session.Current;
        var fingering = session.CurrentFingering;

        session.Skip(Sec(12), 2);

        Assert.Equal(new LongToneAttempt(first, fingering, false, Sec(12), 2), session.Attempts[0]);
        Assert.NotEqual(first, session.Current);
    }

    [Fact]
    public void Counts_passes_skips_and_restarts()
    {
        var session = new LongToneSession(Pool, Fingerings, random: new Random(3));

        session.Pass(Sec(4), 0);
        session.Pass(Sec(8), 3);
        session.Skip(Sec(20), 4);

        Assert.Equal(2, session.PassedCount);
        Assert.Equal(1, session.SkippedCount);
        Assert.Equal(7, session.TotalRestarts);
        Assert.Equal(Sec(6), session.AverageElapsed);
    }

    [Fact]
    public void Average_is_null_when_nothing_passed()
    {
        var session = new LongToneSession(Pool, Fingerings, random: new Random(4));

        session.Skip(Sec(5), 0);

        Assert.Null(session.AverageElapsed);
    }

    [Fact]
    public void Hardest_lists_skipped_first_then_slowest_and_leaves_out_clean_passes()
    {
        var session = new LongToneSession(Pool, Fingerings, random: new Random(5));

        session.Pass(Sec(3.5), 0);
        session.Pass(Sec(9), 2);
        session.Skip(Sec(6), 1);
        session.Pass(Sec(14), 3);
        session.Pass(Sec(5), 1);

        var hardest = session.Hardest();

        Assert.Equal(3, hardest.Count);
        Assert.False(hardest[0].Passed);
        Assert.Equal(Sec(14), hardest[1].Elapsed);
        Assert.Equal(Sec(9), hardest[2].Elapsed);
    }

    [Fact]
    public void An_endless_session_runs_until_finished()
    {
        var session = new LongToneSession(Pool, Fingerings, endless: true, random: new Random(6));

        for (var i = 0; i < 25; i++)
        {
            session.Pass(Sec(4), 0);
        }

        Assert.True(session.IsEndless);
        Assert.Null(session.Length);
        Assert.False(session.IsFinished);

        session.Finish();

        Assert.True(session.IsFinished);
        Assert.Equal(25, session.Attempts.Count);
    }

    [Fact]
    public void Rejects_negative_values()
    {
        var session = new LongToneSession(Pool, Fingerings, random: new Random(7));

        Assert.Throws<ArgumentOutOfRangeException>(() => session.Pass(Sec(-1), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.Pass(Sec(1), -1));
    }

    [Fact]
    public void Every_question_comes_with_a_fingering_that_plays_it()
    {
        var session = new LongToneSession(Pool, Fingerings, endless: true, random: new Random(8));

        for (var i = 0; i < 40; i++)
        {
            Assert.True(Fingerboard.CanPlay(session.CurrentFingering, session.Current));
            session.Pass(Sec(4), 0);
        }
    }

    [Fact]
    public void A_note_with_several_fingerings_is_asked_in_each_of_them()
    {
        // E5는 E현 개방으로도, A현 1포지션 4번으로도 켤 수 있다.
        var session = new LongToneSession([Pitch.Parse("E5"), Pitch.Parse("A4")], Fingerings, endless: true, random: new Random(9));
        var seen = new HashSet<Fingering>();

        for (var i = 0; i < 60; i++)
        {
            if (session.Current == Pitch.Parse("E5"))
            {
                seen.Add(session.CurrentFingering);
            }

            session.Pass(Sec(4), 0);
        }

        Assert.Contains(Fingering.Open(EViolinString.E), seen);
        Assert.Contains(new Fingering(EViolinString.A, Position.First, 4), seen);
    }

    [Fact]
    public void Rejects_a_note_without_any_fingering()
    {
        Assert.Throws<InvalidOperationException>(() => new LongToneSession(Pool, _ => [], random: new Random(10)));
    }
}
