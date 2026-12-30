using Vivi.Core.Music;

namespace Vivi.Core.Quiz;

/// <summary>
/// 음감 훈련 한 판: 짚은 자리의 소리를 들려주고 음 이름을 맞힌다.
/// 문제를 뽑고 정답 수·별을 세는 규칙은 <see cref="QuizRound"/>와 같다.
/// 문제마다 그 음의 운지 하나를 골라 둔다. 기준음(그 현의 개방현)과 정답 화면의 운지 안내에 쓴다.
/// </summary>
public sealed class EarRound
{
    private readonly Func<Pitch, IReadOnlyList<Fingering>> fingeringsOf;
    private readonly Random random;

    /// <param name="pool">문제로 낼 음. 비어 있으면 안 된다.</param>
    /// <param name="fingeringsOf">그 음을 짚을 수 있는 운지들(출제 범위 안). 음마다 하나 이상 있어야 한다.</param>
    /// <param name="random">테스트에서 결과를 고정할 때 넘긴다.</param>
    public EarRound(
        IReadOnlyList<Pitch> pool,
        Func<Pitch, IReadOnlyList<Fingering>> fingeringsOf,
        bool endless = false,
        Random? random = null)
    {
        this.fingeringsOf = fingeringsOf;
        this.random = random ?? Random.Shared;
        Round = endless ? QuizRound.Endless(pool, this.random) : new QuizRound(pool, random: this.random);
        Choices = EarChoice.From(pool);
        CurrentFingering = PickFingering();
    }

    /// <summary>문제 순서와 점수. 결과 화면에 그대로 넘긴다.</summary>
    public QuizRound Round { get; }

    /// <summary>고를 수 있는 답. 출제 범위에 있는 소리만 들어 있다.</summary>
    public IReadOnlyList<EarChoice> Choices { get; }

    public bool IsFinished => Round.IsFinished;

    public Pitch Current => Round.Current;

    /// <summary>지금 문제의 음을 짚는 자리. 그 음의 운지 가운데 하나를 고른 것이다.</summary>
    public Fingering CurrentFingering { get; private set; }

    /// <summary>지금 문제의 기준음: 문제 음을 짚는 현의 개방현.</summary>
    public Pitch Reference => CurrentFingering.String.OpenPitch();

    public bool IsCorrect(EarChoice choice) => choice.Matches(Current);

    public void Record(bool isCorrect)
    {
        Round.Record(isCorrect);
        if (!Round.IsFinished)
        {
            CurrentFingering = PickFingering();
        }
    }

    /// <summary>판을 끝낸다. 무한 모드를 멈출 때 쓴다. 풀고 있던 문제는 세지 않는다.</summary>
    public void Finish() => Round.Finish();

    private Fingering PickFingering()
    {
        var options = fingeringsOf(Round.Current);
        if (options.Count == 0)
        {
            throw new InvalidOperationException($"No fingering for {Round.Current}.");
        }

        return options[random.Next(options.Count)];
    }
}
