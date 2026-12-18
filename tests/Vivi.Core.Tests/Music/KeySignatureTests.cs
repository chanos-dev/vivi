using Vivi.Core.Music;

namespace Vivi.Core.Tests.Music;

public class KeySignatureTests
{
    [Theory]
    [InlineData(0, "C")]
    [InlineData(1, "G")]
    [InlineData(2, "D")]
    [InlineData(3, "A")]
    [InlineData(4, "E")]
    [InlineData(5, "B")]
    [InlineData(6, "F#")]
    [InlineData(7, "C#")]
    [InlineData(-1, "F")]
    [InlineData(-2, "Bb")]
    [InlineData(-3, "Eb")]
    [InlineData(-4, "Ab")]
    [InlineData(-5, "Db")]
    [InlineData(-6, "Gb")]
    [InlineData(-7, "Cb")]
    public void MajorTonic_FollowsCircleOfFifths(int fifths, string expected)
    {
        var tonic = Pitch.Parse(expected + "4");

        Assert.Equal((tonic.Letter, tonic.Accidental), new KeySignature(fifths).MajorTonic);
    }

    [Fact]
    public void DMajor_SharpensFAndC()
    {
        var key = new KeySignature(2);

        Assert.Equal(EAccidental.Sharp, key.AccidentalOf(ENoteLetter.F));
        Assert.Equal(EAccidental.Sharp, key.AccidentalOf(ENoteLetter.C));
        Assert.Equal(EAccidental.Natural, key.AccidentalOf(ENoteLetter.G));
        Assert.True(key.Contains(Pitch.Parse("F#4")));
        Assert.False(key.Contains(Pitch.Parse("F4")));
        Assert.False(key.Contains(Pitch.Parse("Gb4")));
    }

    [Fact]
    public void EFlatMajor_FlattensBEA()
    {
        var key = new KeySignature(-3);

        Assert.Equal(
            [ENoteLetter.E, ENoteLetter.A, ENoteLetter.B],
            Enum.GetValues<ENoteLetter>().Where(l => key.AccidentalOf(l) == EAccidental.Flat));
        Assert.Equal(EAccidental.Flat, key.Kind);
        Assert.Equal(3, key.Count);
    }

    [Fact]
    public void AlteredLetters_FollowTheOrderAccidentalsAreAdded()
    {
        Assert.Equal("FCGDAEB", string.Concat(KeySignature.OrderOf(EAccidental.Sharp)));
        Assert.Equal("BEADGCF", string.Concat(KeySignature.OrderOf(EAccidental.Flat)));
        Assert.Equal("FC", string.Concat(new KeySignature(2).AlteredLetters));
        Assert.Equal("BEA", string.Concat(new KeySignature(-3).AlteredLetters));
        Assert.Empty(KeySignature.None.AlteredLetters);

        foreach (var key in KeySignature.All)
        {
            Assert.All(key.AlteredLetters, l => Assert.Equal(key.Kind, key.AccidentalOf(l)));
        }
    }

    [Fact]
    public void None_IsCMajor()
    {
        Assert.True(KeySignature.None.IsNone);
        Assert.All(Enum.GetValues<ENoteLetter>(), l => Assert.Equal(EAccidental.Natural, KeySignature.None.AccidentalOf(l)));
    }

    [Fact]
    public void All_HasFifteenKeys_AndRejectsOutOfRange()
    {
        Assert.Equal(15, KeySignature.All.Count);
        Assert.Throws<ArgumentOutOfRangeException>(() => new KeySignature(8));
        Assert.False(KeySignature.IsValid(-8));
    }

    [Fact]
    public void GetKeyPlacements_DMajorFirstPosition_UsesHighSecondOnDAndA()
    {
        var key = new KeySignature(2);

        Assert.Equal(
            ["E4", "F#4", "G4", "A4"],
            Fingerboard.GetKeyPlacements(EViolinString.D, Position.First, key).Select(p => p.Pitch.ToString().Replace('♯', '#')));
        Assert.Equal(
            [2, 3, 5, 7],
            Fingerboard.GetKeyPlacements(EViolinString.E, Position.First, key).Select(p => p.Semitones));
        Assert.Equal(
            [2, 4, 6, 7],
            Fingerboard.GetKeyPlacements(EViolinString.G, Position.First, key).Select(p => p.Semitones));
    }

    [Fact]
    public void GetKeyPlacements_NoKey_MatchesPrimaryPlacements()
    {
        foreach (var violinString in EViolinStringExtensions.All)
        {
            foreach (var position in Position.All)
            {
                Assert.Equal(
                    Fingerboard.GetPlacements(violinString, position).Where(p => p.IsPrimary),
                    Fingerboard.GetKeyPlacements(violinString, position, KeySignature.None));
            }
        }
    }

    [Fact]
    public void GetKeyPlacements_EveryPlacementIsAValidFingering_InEveryKey()
    {
        foreach (var key in KeySignature.All)
        {
            foreach (var violinString in EViolinStringExtensions.All)
            {
                foreach (var position in Position.All)
                {
                    var placements = Fingerboard.GetKeyPlacements(violinString, position, key);
                    Assert.Equal(placements.Count, placements.Select(p => p.Semitones).Distinct().Count());
                    Assert.All(placements, p => Assert.True(
                        Fingerboard.CanPlay(new Fingering(violinString, position, p.Finger), p.Pitch),
                        $"{key.Fifths}: {violinString} {position.Number}-{p.Finger} {p.Pitch}"));
                }
            }
        }
    }

    [Fact]
    public void GetKeyPlacements_SkipsSpotThatEqualsOpenString()
    {
        // C♭장조: E현 1포지션 1번은 F♭(= 개방현 E)이라 짚지 않는다.
        var placements = Fingerboard.GetKeyPlacements(EViolinString.E, Position.First, new KeySignature(-7));

        Assert.Equal([2, 3, 4], placements.Select(p => p.Finger));
    }
}
