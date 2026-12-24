namespace Vivi.Core.Practice;

/// <summary>롱톤 한 문제의 진행 상태.</summary>
public enum ELongToneState
{
    /// <summary>정확한 소리를 기다린다(유지 시간 0).</summary>
    Waiting,

    /// <summary>정확 구간 안에서 유지 시간을 세고 있다.</summary>
    Holding,

    /// <summary>유지 시간을 끊김 없이 채웠다.</summary>
    Passed,
}
