using Vivi.Core.Music;
using Vivi.Core.Quiz;

namespace Vivi.Core.Practice;

/// <summary>롱톤 한 문제의 결과.</summary>
/// <param name="Fingering">문제와 함께 제시한 운지.</param>
/// <param name="Passed">유지 시간을 채웠는지. false면 건너뛴 문제다.</param>
/// <param name="Elapsed">문제가 나온 뒤 통과(또는 건너뛰기)까지 걸린 시간.</param>
/// <param name="Restarts">세다가 벗어나서 다시 센 횟수.</param>
public readonly record struct LongToneAttempt(Pitch Pitch, Fingering Fingering, bool Passed, TimeSpan Elapsed, int Restarts);

/// <summary>
/// 롱톤 판정 한 판: 퀴즈처럼 음을 무작위로 내고, 문제마다 통과/건너뜀과 걸린 시간을 모은다.
/// 틀림은 없다. 음을 뽑는 규칙은 <see cref="QuizRound"/>와 같다.
/// 같은 음을 여러 자리에서 짚을 수 있으면 그중 하나를 골라 함께 제시한다(어느 현, 몇 포지션에서 켤지).
/// 소리만으로는 어느 자리에서 켰는지 알 수 없으므로 운지는 안내일 뿐 판정에는 쓰지 않는다.
/// </summary>
public sealed class LongToneSession
{
    private readonly QuizRound round;
    private readonly List<LongToneAttempt> attempts = [];
    private readonly Func<Pitch, IReadOnlyList<Fingering>> fingeringsOf;
    private readonly Random random;

    /// <param name="pool">문제로 낼 음. 비어 있으면 안 된다.</param>
    /// <param name="fingeringsOf">그 음을 짚을 수 있는 운지들(출제 범위 안). 음마다 하나 이상 있어야 한다.</param>
    /// <param name="random">테스트에서 결과를 고정할 때 넘긴다.</param>
    public LongToneSession(
        IReadOnlyList<Pitch> pool,
        Func<Pitch, IReadOnlyList<Fingering>> fingeringsOf,
        bool endless = false,
        Random? random = null)
    {
        this.fingeringsOf = fingeringsOf;
        this.random = random ?? Random.Shared;
        round = endless ? QuizRound.Endless(pool, this.random) : new QuizRound(pool, random: this.random);
        CurrentFingering = PickFingering();
    }

    /// <summary>문제 수. 무한 모드면 null.</summary>
    public int? Length => round.Length;

    public bool IsEndless => round.IsEndless;

    public bool IsFinished => round.IsFinished;

    /// <summary>지금 문제 번호(0부터).</summary>
    public int Index => round.Index;

    public Pitch Current => round.Current;

    /// <summary>지금 문제와 함께 제시하는 운지. 그 음의 운지 가운데 하나를 고른 것이다.</summary>
    public Fingering CurrentFingering { get; private set; }

    public IReadOnlyList<LongToneAttempt> Attempts => attempts;

    public int PassedCount => attempts.Count(a => a.Passed);

    public int SkippedCount => attempts.Count - PassedCount;

    public int TotalRestarts => attempts.Sum(a => a.Restarts);

    /// <summary>통과한 문제의 평균 걸린 시간. 통과한 문제가 없으면 null.</summary>
    public TimeSpan? AverageElapsed => PassedCount == 0
        ? null
        : TimeSpan.FromTicks((long)attempts.Where(a => a.Passed).Average(a => a.Elapsed.Ticks));

    public void Pass(TimeSpan elapsed, int restarts) => Record(true, elapsed, restarts);

    public void Skip(TimeSpan elapsed, int restarts) => Record(false, elapsed, restarts);

    /// <summary>판을 끝낸다. 무한 모드를 멈출 때 쓴다. 풀고 있던 문제는 세지 않는다.</summary>
    public void Finish() => round.Finish();

    /// <summary>
    /// 어려웠던 문제: 건너뛴 것이 먼저, 그다음 오래 걸린 순서. 한 번에 통과한 문제(다시 센 적 없음)는 넣지 않는다.
    /// </summary>
    public IReadOnlyList<LongToneAttempt> Hardest(int count = 3) => attempts
        .Where(a => !a.Passed || a.Restarts > 0)
        .OrderBy(a => a.Passed)
        .ThenByDescending(a => a.Elapsed)
        .Take(count)
        .ToArray();

    private void Record(bool passed, TimeSpan elapsed, int restarts)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(elapsed, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfNegative(restarts);
        attempts.Add(new LongToneAttempt(round.Current, CurrentFingering, passed, elapsed, restarts));
        round.Record(passed);
        if (!round.IsFinished)
        {
            CurrentFingering = PickFingering();
        }
    }

    private Fingering PickFingering()
    {
        var options = fingeringsOf(round.Current);
        if (options.Count == 0)
        {
            throw new InvalidOperationException($"No fingering for {round.Current}.");
        }

        return options[random.Next(options.Count)];
    }
}
