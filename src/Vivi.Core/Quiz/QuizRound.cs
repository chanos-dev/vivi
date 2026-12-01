using System.Runtime.InteropServices;
using Vivi.Core.Music;

namespace Vivi.Core.Quiz;

/// <summary>한 문제의 결과.</summary>
public readonly record struct QuizAnswer(Pitch Pitch, bool IsCorrect);

/// <summary>
/// 퀴즈 한 판: 정해진 수의 문제를 차례로 내고 정답 수, 연속 정답, 별점을 센다.
/// </summary>
public sealed class QuizRound
{
    public const int DefaultLength = 10;

    private readonly List<QuizAnswer> answers = [];

    /// <param name="pool">문제로 낼 음. 비어 있으면 안 된다.</param>
    /// <param name="length">문제 수.</param>
    /// <param name="random">테스트에서 결과를 고정할 때 넘긴다.</param>
    public QuizRound(IReadOnlyList<Pitch> pool, int length = DefaultLength, Random? random = null)
    {
        ArgumentOutOfRangeException.ThrowIfZero(pool.Count, nameof(pool));
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);
        Questions = Draw(pool, length, random ?? Random.Shared);
    }

    public IReadOnlyList<Pitch> Questions { get; }

    public IReadOnlyList<QuizAnswer> Answers => answers;

    /// <summary>지금 풀고 있는 문제 번호(0부터). 다 풀면 문제 수와 같다.</summary>
    public int Index => answers.Count;

    public bool IsFinished => answers.Count == Questions.Count;

    public Pitch Current => IsFinished
        ? throw new InvalidOperationException("The round is finished.")
        : Questions[answers.Count];

    public int CorrectCount => answers.Count(a => a.IsCorrect);

    /// <summary>지금까지 이어진 연속 정답 수.</summary>
    public int Streak { get; private set; }

    public int BestStreak { get; private set; }

    /// <summary>틀린 음. 같은 음은 한 번만, 나온 순서대로.</summary>
    public IReadOnlyList<Pitch> Missed => answers.Where(a => !a.IsCorrect).Select(a => a.Pitch).Distinct().ToArray();

    /// <summary>0~3개. 정답률 90% 이상 3개, 70% 이상 2개, 50% 이상 1개.</summary>
    public int Stars => StarsFor(CorrectCount, Questions.Count);

    public void Record(bool isCorrect)
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("The round is finished.");
        }

        answers.Add(new QuizAnswer(Current, isCorrect));
        Streak = isCorrect ? Streak + 1 : 0;
        BestStreak = Math.Max(BestStreak, Streak);
    }

    public static int StarsFor(int correct, int total)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(total, 1);
        var ratio = (double)correct / total;
        return ratio >= 0.9 ? 3 : ratio >= 0.7 ? 2 : ratio >= 0.5 ? 1 : 0;
    }

    /// <summary>
    /// 음을 섞어 한 바퀴씩 뽑는다. 문제 수가 음의 수보다 많으면 다시 섞어 이어 뽑고,
    /// 음이 둘 이상이면 같은 음이 연달아 나오지 않게 한다.
    /// </summary>
    private static Pitch[] Draw(IReadOnlyList<Pitch> pool, int length, Random random)
    {
        var result = new List<Pitch>(length);
        var bag = new List<Pitch>();

        while (result.Count < length)
        {
            if (bag.Count == 0)
            {
                bag.AddRange(pool);
                random.Shuffle(CollectionsMarshal.AsSpan(bag));
            }

            var pick = bag.Count - 1;
            if (pool.Count > 1 && result.Count > 0 && bag[pick] == result[^1])
            {
                pick = bag.Count > 1 ? 0 : pick;
                if (bag[pick] == result[^1])
                {
                    // 남은 음이 직전 음 하나뿐이면 새로 섞은 묶음에서 뽑는다.
                    bag.Clear();
                    continue;
                }
            }

            result.Add(bag[pick]);
            bag.RemoveAt(pick);
        }

        return result.ToArray();
    }
}
