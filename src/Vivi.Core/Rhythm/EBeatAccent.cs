namespace Vivi.Core.Rhythm;

/// <summary>메트로놈 한 박의 세기. 셀수록 높은 소리로 낸다.</summary>
public enum EBeatAccent
{
    /// <summary>보통 박.</summary>
    Normal,

    /// <summary>묶음의 첫 박(6/8의 4번째 박).</summary>
    Medium,

    /// <summary>마디의 첫 박(강박).</summary>
    Strong,
}
