namespace Vivi.Core.Music;

/// <summary>
/// 바이올린 지판의 음과 운지 관계를 계산한다.
/// </summary>
/// <remarks>
/// p포지션의 f번 손가락은 개방현에서 (p − 1) + f 글자 위의 음을 짚는다.
/// 예를 들어 A현 1포지션 1번은 B, 3포지션 1번은 D다. ♯과 ♭은 같은 손가락을 높게·낮게 짚는 것(high/low)으로 본다.
/// 손 모양의 양 끝 자리는 이웃 글자로도 쓴다: 낮은 1번 자리는 한 글자 아래의 ♯(G현 1포지션의 G♯ = A♭ 자리),
/// 높은 4번 자리는 한 글자 위의 ♭(G현 1포지션의 E♭ = D♯ 자리)이다.
/// </remarks>
public static class Fingerboard
{
    public const int FingerCount = 4;

    /// <summary>
    /// 표기된 음을 낼 수 있는 모든 운지. 운지 퀴즈에서는 이 중 어느 것이든 정답이다.
    /// </summary>
    /// <param name="pitch">표기된 음.</param>
    /// <param name="minPosition">포함할 가장 낮은 포지션 번호.</param>
    /// <param name="maxPosition">포함할 가장 높은 포지션 번호.</param>
    public static IReadOnlyList<Fingering> GetFingerings(
        Pitch pitch, int minPosition = Position.MinNumber, int maxPosition = Position.MaxNumber)
    {
        var result = new List<Fingering>();
        foreach (var violinString in EViolinStringExtensions.All)
        {
            var open = violinString.OpenPitch();
            var semitones = pitch.Midi - open.Midi;
            var letterSteps = pitch.DiatonicIndex - open.DiatonicIndex;

            if (semitones < 0)
            {
                continue;
            }

            if (semitones == 0 && letterSteps == 0)
            {
                result.Add(Fingering.Open(violinString));
                continue;
            }

            // 손 모양의 양 끝: ♯은 한 글자 위를 짚는 1번을 낮게, ♭은 한 글자 아래를 짚는 4번을 높게 짚어도 된다.
            if (pitch.Accidental == EAccidental.Sharp)
            {
                Add(letterSteps + 1, 1);
            }

            for (var finger = 1; finger <= FingerCount; finger++)
            {
                Add(letterSteps - finger + 1, finger);
            }

            if (pitch.Accidental == EAccidental.Flat)
            {
                Add(letterSteps - FingerCount, FingerCount);
            }

            void Add(int positionNumber, int finger)
            {
                if (positionNumber >= Math.Max(minPosition, Position.MinNumber) &&
                    positionNumber <= Math.Min(maxPosition, Position.MaxNumber))
                {
                    result.Add(new Fingering(violinString, new Position(positionNumber), finger));
                }
            }
        }

        return result;
    }

    /// <summary>운지 퀴즈 판정: 이 운지로 해당 음을 낼 수 있는가.</summary>
    public static bool CanPlay(Fingering fingering, Pitch pitch) => GetFingerings(pitch).Contains(fingering);

    /// <summary>
    /// 한 현·한 포지션에서 각 손가락(1~4)이 짚을 수 있는 음들: 기본 글자의 ♭·내추럴·♯. 낮은 음부터 정렬된다.
    /// </summary>
    public static IReadOnlyList<IReadOnlyList<Pitch>> GetFingerPitches(EViolinString violinString, Position position)
    {
        var open = violinString.OpenPitch();
        var fingers = new List<IReadOnlyList<Pitch>>(FingerCount);

        for (var finger = 1; finger <= FingerCount; finger++)
        {
            var diatonic = open.DiatonicIndex + position.Number - 1 + finger;
            var letter = (ENoteLetter)(diatonic % 7);
            var octave = diatonic / 7;
            fingers.Add(
            [
                new Pitch(letter, EAccidental.Flat, octave),
                new Pitch(letter, EAccidental.Natural, octave),
                new Pitch(letter, EAccidental.Sharp, octave),
            ]);
        }

        return fingers;
    }

    /// <summary>
    /// 한 현·한 포지션에서 조표에 맞게 각 손가락이 짚는 자리. 손가락 순서대로 돌려준다.
    /// </summary>
    /// <remarks>
    /// 음 이름은 조표의 표기를 그대로 쓴다(C♯장조의 E♯처럼 드문 표기도 바꾸지 않는다).
    /// 개방현과 같은 소리가 되는 자리(C♭장조에서 E현 1포지션 1번의 F♭)는 손가락으로 짚지 않으므로 뺀다.
    /// </remarks>
    public static IReadOnlyList<FingerPlacement> GetKeyPlacements(
        EViolinString violinString, Position position, KeySignature key)
    {
        var openMidi = violinString.OpenPitch().Midi;
        var result = new List<FingerPlacement>(FingerCount);

        var fingers = GetFingerPitches(violinString, position);
        for (var finger = 1; finger <= FingerCount; finger++)
        {
            var pitch = fingers[finger - 1].First(key.Contains);
            if (pitch.Midi > openMidi)
            {
                var reach = (EFingerReach)(int)pitch.Accidental;
                result.Add(new FingerPlacement(violinString, finger, pitch, pitch.Midi - openMidi, reach));
            }
        }

        return result;
    }

    /// <summary>
    /// 넥 그림용: 한 현·한 포지션에서 손가락들이 짚는 자리(기본·낮게·높게). 반음 거리 → 손가락 순으로 정렬된다.
    /// </summary>
    /// <remarks>
    /// E♯·B♯·C♭·F♭처럼 드문 표기는 같은 소리의 흔한 표기(F·C·B·E)로 바꿔 쓴다.
    /// 다만 그 자리에 이미 다른 손가락이 있거나 개방현 자리면 넣지 않는다.
    /// 손 모양의 양 끝인 낮은 1번과 높은 4번 자리에는 이웃 글자의 표기도 함께 넣는다
    /// (G현 1포지션 낮은 1번: A♭과 G♯, 높은 4번: D♯과 E♭).
    /// </remarks>
    public static IReadOnlyList<FingerPlacement> GetPlacements(EViolinString violinString, Position position)
    {
        var openMidi = violinString.OpenPitch().Midi;
        var fingers = GetFingerPitches(violinString, position);
        var result = new List<FingerPlacement>();
        var rare = new List<FingerPlacement>();

        for (var finger = 1; finger <= FingerCount; finger++)
        {
            foreach (var pitch in fingers[finger - 1])
            {
                var reach = (EFingerReach)(int)pitch.Accidental;
                var placement = new FingerPlacement(violinString, finger, pitch, pitch.Midi - openMidi, reach);
                (pitch.IsCommonSpelling ? result : rare).Add(placement);
            }
        }

        // 손 모양의 양 끝(낮은 1번, 높은 4번) 자리는 이웃 글자의 ♯·♭으로도 쓴다.
        // 예: G현 1포지션 낮은 1번은 A♭이면서 G♯, 높은 4번은 D♯이면서 E♭. GetFingerings의 규칙과 같다.
        foreach (var edge in result.Where(IsHandEdge).ToArray())
        {
            var other = Pitch.FromMidi(edge.Pitch.Midi, preferFlat: edge.Reach == EFingerReach.High);
            result.Add(edge with { Pitch = other });
        }

        foreach (var placement in rare)
        {
            if (placement.Semitones > 0 && result.All(p => p.Semitones != placement.Semitones))
            {
                var respelled = Pitch.FromMidi(placement.Pitch.Midi, preferFlat: placement.Reach == EFingerReach.Low);
                result.Add(placement with { Pitch = respelled });
            }
        }

        return result.OrderBy(p => p.Semitones).ThenBy(p => p.Finger).ToArray();
    }

    /// <summary>낮은 1번 또는 높은 4번 자리(이웃 손가락과 겹치지 않는 손 모양의 끝)인가.</summary>
    private static bool IsHandEdge(FingerPlacement placement) =>
        (placement.Finger == 1 && placement.Reach == EFingerReach.Low) ||
        (placement.Finger == FingerCount && placement.Reach == EFingerReach.High);
}
