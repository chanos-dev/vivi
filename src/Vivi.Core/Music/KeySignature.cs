namespace Vivi.Core.Music;

/// <summary>
/// 조표. <see cref="Fifths"/>가 양수면 ♯의 개수, 음수면 ♭의 개수, 0이면 조표 없음(C장조)이다.
/// ♯은 F C G D A E B 순서로, ♭은 그 반대 순서로 붙는다.
/// </summary>
public readonly record struct KeySignature
{
    public const int MaxAccidentals = 7;

    /// <summary>♯이 붙는 글자 순서. ♭은 뒤에서부터다.</summary>
    private static readonly ENoteLetter[] SharpOrder =
    [
        ENoteLetter.F, ENoteLetter.C, ENoteLetter.G, ENoteLetter.D, ENoteLetter.A, ENoteLetter.E, ENoteLetter.B,
    ];

    private static readonly ENoteLetter[] FlatOrder = SharpOrder.Reverse().ToArray();

    public KeySignature(int fifths)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(fifths, -MaxAccidentals);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(fifths, MaxAccidentals);
        Fifths = fifths;
    }

    /// <summary>5도권에서의 위치. +2 = ♯ 2개(D장조), −3 = ♭ 3개(E♭장조).</summary>
    public int Fifths { get; }

    /// <summary>조표 없음(C장조).</summary>
    public static KeySignature None => default;

    /// <summary>♭ 7개부터 ♯ 7개까지 15개.</summary>
    public static IReadOnlyList<KeySignature> All { get; } =
        Enumerable.Range(-MaxAccidentals, MaxAccidentals * 2 + 1).Select(f => new KeySignature(f)).ToArray();

    public bool IsNone => Fifths == 0;

    /// <summary>조표에 붙은 ♯ 또는 ♭의 개수.</summary>
    public int Count => Math.Abs(Fifths);

    /// <summary>조표에 쓰는 기호. 조표가 없으면 <see cref="EAccidental.Natural"/>.</summary>
    public EAccidental Kind => (EAccidental)Math.Sign(Fifths);

    /// <summary>장조로 읽을 때의 으뜸음(글자와 임시표). 예: ♯ 2개 → D, ♭ 2개 → B♭.</summary>
    public (ENoteLetter Letter, EAccidental Accidental) MajorTonic
    {
        get
        {
            // 완전5도 위는 네 글자 위다.
            var letter = (ENoteLetter)(((Fifths * 4) % 7 + 7) % 7);
            return (letter, AccidentalOf(letter));
        }
    }

    /// <summary>이 조표에서 ♯ 또는 ♭이 붙은 글자들. 붙는 순서대로다(D장조: F, C).</summary>
    public IReadOnlyList<ENoteLetter> AlteredLetters => OrderOf(Kind).Take(Count).ToArray();

    /// <summary>
    /// 조표에 기호가 붙는 글자 순서. ♯은 F C G D A E B, ♭은 B E A D G C F.
    /// 조표의 기호가 n개면 이 순서의 앞에서 n개에 붙는다.
    /// </summary>
    public static IReadOnlyList<ENoteLetter> OrderOf(EAccidental kind) => kind switch
    {
        EAccidental.Sharp => SharpOrder,
        EAccidental.Flat => FlatOrder,
        _ => [],
    };

    public static bool IsValid(int fifths) => fifths is >= -MaxAccidentals and <= MaxAccidentals;

    /// <summary>이 조표에서 해당 글자에 붙는 임시표.</summary>
    public EAccidental AccidentalOf(ENoteLetter letter)
    {
        var sharpIndex = Array.IndexOf(SharpOrder, letter);
        if (Fifths > 0 && sharpIndex < Fifths)
        {
            return EAccidental.Sharp;
        }

        if (Fifths < 0 && SharpOrder.Length - 1 - sharpIndex < -Fifths)
        {
            return EAccidental.Flat;
        }

        return EAccidental.Natural;
    }

    /// <summary>표기된 음이 이 조의 음계에 속하는가(임시표가 조표와 같은가).</summary>
    public bool Contains(Pitch pitch) => pitch.Accidental == AccidentalOf(pitch.Letter);
}
