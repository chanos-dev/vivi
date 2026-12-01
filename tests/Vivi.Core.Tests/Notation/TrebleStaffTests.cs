using Vivi.Core.Music;
using Vivi.Core.Notation;

namespace Vivi.Core.Tests.Notation;

public class TrebleStaffTests
{
    [Theory]
    [InlineData("E4", 0)]
    [InlineData("F4", 1)]
    [InlineData("G4", 2)]
    [InlineData("F5", 8)]
    [InlineData("C4", -2)]
    [InlineData("G3", -5)]
    [InlineData("C#4", -2)]
    [InlineData("Db4", -1)]
    [InlineData("A5", 10)]
    public void StepOf_CountsLinesAndSpacesFromBottomLine(string pitch, int expected)
    {
        Assert.Equal(expected, TrebleStaff.StepOf(Pitch.Parse(pitch)));
    }

    [Theory]
    [InlineData(0, new int[0])]
    [InlineData(9, new int[0])]
    [InlineData(-1, new int[0])]     // D4: 오선 바로 아래 칸
    [InlineData(-2, new[] { -2 })]   // C4
    [InlineData(-3, new[] { -2 })]   // B3
    [InlineData(-5, new[] { -2, -4 })] // G3
    [InlineData(10, new[] { 10 })]   // A5
    [InlineData(13, new[] { 10, 12 })] // D6
    public void LedgerLineSteps(int step, int[] expected)
    {
        Assert.Equal(expected, TrebleStaff.LedgerLineSteps(step));
    }

    [Fact]
    public void IsOnLine_HandlesNegativeSteps()
    {
        Assert.True(TrebleStaff.IsOnLine(-2));
        Assert.False(TrebleStaff.IsOnLine(-3));
        Assert.True(TrebleStaff.IsOnLine(8));
        Assert.False(TrebleStaff.IsOnLine(9));
    }
}
