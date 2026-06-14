using FTK_MultiMax_Rework_v2.Logic;
using Xunit;

namespace FTK_MultiMax_Rework_v2.Tests;

public class UILayoutCalculatorTests
{
    private const float Tolerance = 0.001f;

    // --- CalculateHudXPosition ---

    [Theory]
    [InlineData(0, 3, 725f, -725f)]
    [InlineData(2, 3, 725f, 725f)]
    [InlineData(1, 3, 725f, 0f)]
    public void CalculateHudXPosition_ReturnsExpected(int turnIndex, int maxPlayers, float delta, float expected)
    {
        float result = UILayoutCalculator.CalculateHudXPosition(turnIndex, maxPlayers, delta);
        Assert.InRange(result, expected - Tolerance, expected + Tolerance);
    }

    [Fact]
    public void CalculateHudXPosition_FourPlayers_ProperlySpaced()
    {
        float p0 = UILayoutCalculator.CalculateHudXPosition(0, 4);
        float p3 = UILayoutCalculator.CalculateHudXPosition(3, 4);

        Assert.InRange(p0, -725f - Tolerance, -725f + Tolerance);
        Assert.InRange(p3, 725f - Tolerance, 725f + Tolerance);
    }

    [Fact]
    public void CalculateHudXPosition_FivePlayers_EvenSpacing()
    {
        var positions = new float[5];
        for (int i = 0; i < 5; i++)
            positions[i] = UILayoutCalculator.CalculateHudXPosition(i, 5);

        // Check even spacing
        for (int i = 1; i < 5; i++)
        {
            float gap = positions[i] - positions[i - 1];
            Assert.InRange(gap, 362.5f - Tolerance, 362.5f + Tolerance);
        }
    }

    [Fact]
    public void CalculateHudXPosition_SinglePlayer_ReturnsNegDelta()
    {
        float result = UILayoutCalculator.CalculateHudXPosition(0, 1);
        Assert.InRange(result, -725f - Tolerance, -725f + Tolerance);
    }

    // --- CalculateHudScale ---

    [Fact]
    public void CalculateHudScale_ThreePlayers_ReturnsValidScale()
    {
        float scale = UILayoutCalculator.CalculateHudScale(3);
        Assert.True(scale > 0f);
        Assert.True(scale <= 1f);
    }

    [Fact]
    public void CalculateHudScale_MorePlayers_SmallerScale()
    {
        float scale3 = UILayoutCalculator.CalculateHudScale(3, hudWidth: 500f);
        float scale5 = UILayoutCalculator.CalculateHudScale(5, hudWidth: 500f);

        Assert.True(scale5 <= scale3);
    }

    [Fact]
    public void CalculateHudScale_ZeroEffectiveWidth_ReturnsOne()
    {
        float scale = UILayoutCalculator.CalculateHudScale(5, hudWidth: 100f, widthOffset: 220f);
        Assert.InRange(scale, 1f - Tolerance, 1f + Tolerance);
    }

    [Fact]
    public void CalculateHudScale_NeverExceedsOne()
    {
        for (int players = 1; players <= 10; players++)
        {
            float scale = UILayoutCalculator.CalculateHudScale(players, hudWidth: 400f);
            Assert.True(scale <= 1f + Tolerance);
        }
    }

    // --- CalculateCharacterCreateX ---

    [Theory]
    [InlineData(0, 3, -550f)]
    [InlineData(2, 3, 550f)]
    [InlineData(1, 3, 0f)]
    public void CalculateCharacterCreateX_ReturnsExpected(int index, int totalSlots, float expected)
    {
        float result = UILayoutCalculator.CalculateCharacterCreateX(index, totalSlots);
        Assert.InRange(result, expected - Tolerance, expected + Tolerance);
    }

    [Fact]
    public void CalculateCharacterCreateX_FiveSlots_SymmetricAroundZero()
    {
        float first = UILayoutCalculator.CalculateCharacterCreateX(0, 5);
        float last = UILayoutCalculator.CalculateCharacterCreateX(4, 5);
        float mid = UILayoutCalculator.CalculateCharacterCreateX(2, 5);

        Assert.InRange(first + last, -Tolerance, Tolerance);
        Assert.InRange(mid, 0f - Tolerance, 0f + Tolerance);
    }

    [Fact]
    public void CalculateCharacterCreateX_SingleSlot_ReturnsZero()
    {
        Assert.InRange(UILayoutCalculator.CalculateCharacterCreateX(0, 1), -Tolerance, Tolerance);
    }

    // --- CalculateGoldMenuEntries ---

    [Theory]
    [InlineData(3, 1)]
    [InlineData(4, 2)]
    [InlineData(5, 3)]
    [InlineData(2, 0)]
    [InlineData(1, 0)]
    public void CalculateGoldMenuEntries_ReturnsExpected(int maxPlayers, int expected)
    {
        Assert.Equal(expected, UILayoutCalculator.CalculateGoldMenuEntries(maxPlayers));
    }

    // --- CalculateGivePopupCount ---

    [Theory]
    [InlineData(3, 2)]
    [InlineData(4, 3)]
    [InlineData(5, 4)]
    [InlineData(1, 0)]
    public void CalculateGivePopupCount_ReturnsExpected(int maxPlayers, int expected)
    {
        Assert.Equal(expected, UILayoutCalculator.CalculateGivePopupCount(maxPlayers));
    }

    // --- CalculateDesiredHudArraySize ---

    [Theory]
    [InlineData(5, 3, 5)]
    [InlineData(3, 3, 3)]
    [InlineData(2, 3, 3)]
    [InlineData(4, 3, 4)]
    [InlineData(1, 1, 1)]
    public void CalculateDesiredHudArraySize_ReturnsMax(int maxEnemies, int minimum, int expected)
    {
        Assert.Equal(expected, UILayoutCalculator.CalculateDesiredHudArraySize(maxEnemies, minimum));
    }

    // --- ClampHudIndex ---

    [Theory]
    [InlineData(0, 5, 0)]
    [InlineData(4, 5, 4)]
    [InlineData(5, 5, 4)]
    [InlineData(10, 3, 2)]
    [InlineData(-1, 5, 0)]
    [InlineData(0, 0, 0)]
    public void ClampHudIndex_ClampsCorrectly(int turnIndex, int arrayLength, int expected)
    {
        Assert.Equal(expected, UILayoutCalculator.ClampHudIndex(turnIndex, arrayLength));
    }
}
