namespace Vivi.Core.Tuning;

/// <summary>
/// 튜너의 정확 구간(허용 오차, ±센트). 소리는 정확히 0센트에 머물 수 없으므로 이 구간 안이면 정확으로 본다.
/// </summary>
public static class TunerTolerance
{
    public const int DefaultCents = 10;

    /// <summary>고를 수 있는 값. 너그러운 것부터.</summary>
    public static IReadOnlyList<int> Options { get; } = [10, 5, 2];

    public static bool IsValid(int cents) => Options.Contains(cents);

    /// <summary>저장된 값이 고를 수 있는 값이 아니면 기본값으로 돌린다.</summary>
    public static int Normalize(int cents) => IsValid(cents) ? cents : DefaultCents;
}
