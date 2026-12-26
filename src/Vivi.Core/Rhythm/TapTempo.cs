namespace Vivi.Core.Rhythm;

/// <summary>
/// 두드려서 빠르기 맞추기. 박에 맞춰 두드린 간격의 평균으로 빠르기를 잡는다.
/// </summary>
public sealed class TapTempo
{
    /// <summary>이보다 오래 쉬었다 두드리면 처음부터 새로 잰다. 가장 느린 빠르기(40 BPM)의 간격이 1.5초다.</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);

    /// <summary>평균에 넣는 최근 간격 수. 빠르기를 바꿔 두드리면 곧 따라온다.</summary>
    public const int MaxIntervals = 4;

    private readonly List<TimeSpan> taps = [];

    /// <summary>이어서 두드린 횟수.</summary>
    public int Count => taps.Count;

    /// <summary>한 번 두드린 것을 넣는다. 두 번째부터 빠르기를 돌려준다.</summary>
    /// <param name="now">두드린 시각(단조 증가하는 시계).</param>
    public int? Tap(TimeSpan now)
    {
        if (taps.Count > 0 && now - taps[^1] > Timeout)
        {
            taps.Clear();
        }

        taps.Add(now);
        if (taps.Count > MaxIntervals + 1)
        {
            taps.RemoveAt(0);
        }

        if (taps.Count < 2)
        {
            return null;
        }

        var minutesPerBeat = (taps[^1] - taps[0]).TotalMinutes / (taps.Count - 1);
        return minutesPerBeat > 0 ? Tempo.Clamp((int)Math.Round(1 / minutesPerBeat)) : null;
    }

    public void Reset() => taps.Clear();
}
