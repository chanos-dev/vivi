namespace Vivi.Core.Tuning;

/// <summary>목표 음과 비교한 상태.</summary>
public enum ETunerState
{
    /// <summary>허용 오차 안.</summary>
    InTune,

    /// <summary>목표보다 낮다.</summary>
    Low,

    /// <summary>목표보다 높다.</summary>
    High,
}
