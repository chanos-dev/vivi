using Vivi.Core.Music;

namespace Vivi.Display;

/// <summary>넥 위의 한 점. 같은 현·같은 자리(반음 거리)를 짚는 운지들을 묶는다(예: 높은 2번 C♯ = 낮은 3번 D♭).</summary>
/// <param name="String">현.</param>
/// <param name="Semitones">개방현에서의 반음 거리.</param>
/// <param name="Entries">이 자리를 짚는 운지들. 대표 운지가 맨 앞이다.</param>
/// <param name="IsPrimary">
/// 채운 점(손가락 번호 표시)으로 그리는가. 조표가 없으면 내추럴 자리, 조표가 있으면 그 조에 속한 자리다.
/// 나머지는 작은 빈 점으로 그린다.
/// </param>
public sealed record NeckMarker(
    EViolinString String, int Semitones, IReadOnlyList<FingerPlacement> Entries, bool IsPrimary)
{
    /// <summary>점에 표시할 대표 운지.</summary>
    public FingerPlacement Lead => Entries[0];

    /// <summary>한 포지션의 모든 점. 조표를 주면 그 조의 음이 대표 운지가 된다.</summary>
    public static IReadOnlyList<NeckMarker> Build(Position position, KeySignature key = default) =>
        EViolinStringExtensions.All.SelectMany(s => Build(s, position, key)).ToArray();

    private static IEnumerable<NeckMarker> Build(EViolinString violinString, Position position, KeySignature key)
    {
        // 조표의 표기(C♯장조의 E♯ 등)는 GetPlacements에 없을 수 있어 따로 받아 합친다.
        var inKey = Fingerboard.GetKeyPlacements(violinString, position, key).ToDictionary(p => p.Semitones);
        var others = Fingerboard.GetPlacements(violinString, position).ToLookup(p => p.Semitones);

        foreach (var semitones in inKey.Keys.Union(others.Select(g => g.Key)).Order())
        {
            if (inKey.TryGetValue(semitones, out var lead))
            {
                FingerPlacement[] entries = [lead, .. others[semitones].Where(p => p.Pitch != lead.Pitch)];
                yield return new NeckMarker(violinString, semitones, entries, IsPrimary: true);
            }
            else
            {
                yield return new NeckMarker(violinString, semitones, others[semitones].ToArray(), IsPrimary: false);
            }
        }
    }
}
