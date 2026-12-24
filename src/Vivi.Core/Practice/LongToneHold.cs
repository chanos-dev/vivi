namespace Vivi.Core.Practice;

/// <summary>
/// 롱톤 한 문제의 유지 시간을 센다. 정확 구간 안에 머무는 동안만 시간이 흐르고,
/// 벗어나거나 소리가 끊기면 0부터 다시 센다.
/// </summary>
public sealed class LongToneHold
{
    public static readonly TimeSpan DefaultDuration = TimeSpan.FromSeconds(3);

    /// <summary>검출값이 한순간 튀는 것은 봐준다. 이보다 오래 벗어나야 다시 센다.</summary>
    public static readonly TimeSpan DefaultGrace = TimeSpan.FromMilliseconds(200);

    /// <summary>이보다 짧게 세다가 끊긴 것은 "다시 센 횟수"에 넣지 않는다(음을 찾는 중의 스침).</summary>
    public static readonly TimeSpan MinCountedHold = TimeSpan.FromMilliseconds(500);

    private TimeSpan? startedAt;
    private TimeSpan lastInTuneAt;

    public LongToneHold(TimeSpan? duration = null, TimeSpan? grace = null)
    {
        Duration = duration ?? DefaultDuration;
        Grace = grace ?? DefaultGrace;
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(Duration, TimeSpan.Zero, nameof(duration));
        ArgumentOutOfRangeException.ThrowIfLessThan(Grace, TimeSpan.Zero, nameof(grace));
    }

    /// <summary>끊김 없이 채워야 하는 시간.</summary>
    public TimeSpan Duration { get; }

    public TimeSpan Grace { get; }

    public ELongToneState State { get; private set; }

    /// <summary>지금까지 끊김 없이 유지한 시간(0 ~ <see cref="Duration"/>).</summary>
    public TimeSpan Held { get; private set; }

    /// <summary>세다가 벗어나서 처음부터 다시 센 횟수.</summary>
    public int Restarts { get; private set; }

    /// <summary>검출 결과 하나를 반영한다.</summary>
    /// <param name="now">단조 증가하는 시각.</param>
    /// <param name="inTune">목표 음의 정확 구간 안인지. 소리가 없으면 false.</param>
    public void Update(TimeSpan now, bool inTune)
    {
        if (State == ELongToneState.Passed)
        {
            return;
        }

        if (inTune)
        {
            startedAt ??= now;
            lastInTuneAt = now;
            Held = now - startedAt.Value;
            if (Held >= Duration)
            {
                Held = Duration;
                State = ELongToneState.Passed;
            }
            else
            {
                State = ELongToneState.Holding;
            }
        }
        else if (startedAt is { } start && now - lastInTuneAt > Grace)
        {
            if (lastInTuneAt - start >= MinCountedHold)
            {
                Restarts++;
            }

            startedAt = null;
            Held = TimeSpan.Zero;
            State = ELongToneState.Waiting;
        }
    }
}
