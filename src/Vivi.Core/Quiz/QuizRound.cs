using System.Runtime.InteropServices;
using Vivi.Core.Music;

namespace Vivi.Core.Quiz;

/// <summary>한 문제의 결과.</summary>
public readonly record struct QuizAnswer(Pitch Pitch, bool IsCorrect);

/// <summary>
/// 퀴즈 한 판: 문제를 차례로 내고 정답 수, 연속 정답, 별점을 센다.
/// 문제 수가 정해진 판은 다 풀면 끝나고, 무한 모드(<see cref="Endless"/>)는 <see cref="Finish"/>를 부를 때까지 계속 낸다.
/// </summary>
public sealed class QuizRound
{
    public const int DefaultLength = 10;

    private readonly IReadOnlyList<Pitch> pool;
    private readonly Random random;
    private readonly List<Pitch> bag = [];
    private readonly List<Pitch> questions = [];
    private readonly List<QuizAnswer> answers = [];
    private bool stopped;

    /// <param name="pool">문제로 낼 음. 비어 있으면 안 된다.</param>
    /// <param name="length">문제 수.</param>
    /// <param name="random">테스트에서 결과를 고정할 때 넘긴다.</param>
    public QuizRound(IReadOnlyList<Pitch> pool, int length = DefaultLength, Random? random = null)
        : this(pool, (int?)length, random)
    {
    }

    private QuizRound(IReadOnlyList<Pitch> pool, int? length, Random? random)
    {
        ArgumentOutOfRangeException.ThrowIfZero(pool.Count, nameof(pool));
        if (length is { } count)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(count, 1, nameof(length));
        }

        this.pool = pool;
        this.random = random ?? Random.Shared;
        Length = length;

        // 무한 모드는 지금 풀 문제 하나만 미리 뽑아 둔다.
        for (var i = 0; i < (length ?? 1); i++)
        {
            questions.Add(Draw());
        }
    }

    /// <summary>문제 수를 정하지 않은 판. <see cref="Finish"/>를 부를 때까지 계속 낸다.</summary>
    public static QuizRound Endless(IReadOnlyList<Pitch> pool, Random? random = null) => new(pool, null, random);

    /// <summary>문제 수. 무한 모드면 null.</summary>
    public int? Length { get; }

    public bool IsEndless => Length is null;

    /// <summary>낸 문제들. 무한 모드에서는 지금 풀고 있는 문제까지만 들어 있다.</summary>
    public IReadOnlyList<Pitch> Questions => questions;

    public IReadOnlyList<QuizAnswer> Answers => answers;

    /// <summary>지금 풀고 있는 문제 번호(0부터). 다 풀면 문제 수와 같다.</summary>
    public int Index => answers.Count;

    public bool IsFinished => stopped || answers.Count == Length;

    public Pitch Current => IsFinished
        ? throw new InvalidOperationException("The round is finished.")
        : questions[answers.Count];

    public int CorrectCount => answers.Count(a => a.IsCorrect);

    /// <summary>지금까지 이어진 연속 정답 수.</summary>
    public int Streak { get; private set; }

    public int BestStreak { get; private set; }

    /// <summary>틀린 음. 같은 음은 한 번만, 나온 순서대로.</summary>
    public IReadOnlyList<Pitch> Missed => answers.Where(a => !a.IsCorrect).Select(a => a.Pitch).Distinct().ToArray();

    /// <summary>0~3개. 정답률 90% 이상 3개, 70% 이상 2개, 50% 이상 1개. 무한 모드는 푼 문제 수가 기준이다.</summary>
    public int Stars => (Length ?? answers.Count) is var total and > 0 ? StarsFor(CorrectCount, total) : 0;

    public void Record(bool isCorrect)
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("The round is finished.");
        }

        answers.Add(new QuizAnswer(Current, isCorrect));
        Streak = isCorrect ? Streak + 1 : 0;
        BestStreak = Math.Max(BestStreak, Streak);

        if (IsEndless)
        {
            questions.Add(Draw());
        }
    }

    /// <summary>판을 끝낸다. 무한 모드를 멈출 때 쓴다. 풀고 있던 문제는 세지 않는다.</summary>
    public void Finish() => stopped = true;

    public static int StarsFor(int correct, int total)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(total, 1);
        var ratio = (double)correct / total;
        return ratio >= 0.9 ? 3 : ratio >= 0.7 ? 2 : ratio >= 0.5 ? 1 : 0;
    }

    /// <summary>
    /// 다음 문제를 뽑는다. 음을 섞어 한 바퀴씩 뽑고, 다 뽑으면 다시 섞어 이어 뽑는다.
    /// 음이 둘 이상이면 같은 음이 연달아 나오지 않게 한다.
    /// </summary>
    private Pitch Draw()
    {
        while (true)
        {
            if (bag.Count == 0)
            {
                bag.AddRange(pool);
                random.Shuffle(CollectionsMarshal.AsSpan(bag));
            }

            var pick = bag.Count - 1;
            if (pool.Count > 1 && questions.Count > 0 && bag[pick] == questions[^1])
            {
                pick = bag.Count > 1 ? 0 : pick;
                if (bag[pick] == questions[^1])
                {
                    // 남은 음이 직전 음 하나뿐이면 새로 섞은 묶음에서 뽑는다.
                    bag.Clear();
                    continue;
                }
            }

            var pitch = bag[pick];
            bag.RemoveAt(pick);
            return pitch;
        }
    }
}
