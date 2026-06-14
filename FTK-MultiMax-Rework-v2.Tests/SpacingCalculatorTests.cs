using FTK_MultiMax_Rework_v2.Logic;
using Xunit;

namespace FTK_MultiMax_Rework_v2.Tests;

public class SpacingCalculatorTests
{
    private const float Tolerance = 0.001f;

    // --- CalculateEvenPosition ---

    [Fact]
    public void CalculateEvenPosition_SingleEnemy_ReturnsZero()
    {
        Assert.Equal(0f, SpacingCalculator.CalculateEvenPosition(0, 1, 6.5f));
    }

    [Fact]
    public void CalculateEvenPosition_TwoEnemies_ReturnsBounds()
    {
        float left = SpacingCalculator.CalculateEvenPosition(0, 2, 6.5f);
        float right = SpacingCalculator.CalculateEvenPosition(1, 2, 6.5f);

        Assert.InRange(left, -3.25f - Tolerance, -3.25f + Tolerance);
        Assert.InRange(right, 3.25f - Tolerance, 3.25f + Tolerance);
    }

    [Fact]
    public void CalculateEvenPosition_ThreeEnemies_EvenlySpaced()
    {
        float first = SpacingCalculator.CalculateEvenPosition(0, 3, 6.5f);
        float second = SpacingCalculator.CalculateEvenPosition(1, 3, 6.5f);
        float third = SpacingCalculator.CalculateEvenPosition(2, 3, 6.5f);

        Assert.InRange(first, -3.25f - Tolerance, -3.25f + Tolerance);
        Assert.InRange(second, 0f - Tolerance, 0f + Tolerance);
        Assert.InRange(third, 3.25f - Tolerance, 3.25f + Tolerance);
    }

    [Fact]
    public void CalculateEvenPosition_FiveEnemies_SymmetricAroundZero()
    {
        float first = SpacingCalculator.CalculateEvenPosition(0, 5, 6.5f);
        float last = SpacingCalculator.CalculateEvenPosition(4, 5, 6.5f);
        float mid = SpacingCalculator.CalculateEvenPosition(2, 5, 6.5f);

        Assert.InRange(first, -3.25f - Tolerance, -3.25f + Tolerance);
        Assert.InRange(last, 3.25f - Tolerance, 3.25f + Tolerance);
        Assert.InRange(mid, 0f - Tolerance, 0f + Tolerance);
    }

    // --- CalculateEvenPositions ---

    [Fact]
    public void CalculateEvenPositions_ReturnsCorrectCount()
    {
        var positions = SpacingCalculator.CalculateEvenPositions(5, 6.5f);
        Assert.Equal(5, positions.Length);
    }

    [Fact]
    public void CalculateEvenPositions_FirstAndLastMatchBounds()
    {
        var positions = SpacingCalculator.CalculateEvenPositions(4, 10f);

        Assert.InRange(positions[0], -5f - Tolerance, -5f + Tolerance);
        Assert.InRange(positions[3], 5f - Tolerance, 5f + Tolerance);
    }

    [Fact]
    public void CalculateEvenPositions_EvenlySpaced()
    {
        var positions = SpacingCalculator.CalculateEvenPositions(4, 6f);

        for (int i = 1; i < positions.Length; i++)
        {
            float gap = positions[i] - positions[i - 1];
            Assert.InRange(gap, 2f - Tolerance, 2f + Tolerance);
        }
    }

    [Fact]
    public void CalculateEvenPositions_ZeroWidth_AllZero()
    {
        var positions = SpacingCalculator.CalculateEvenPositions(3, 0f);
        Assert.All(positions, p => Assert.InRange(p, -Tolerance, Tolerance));
    }

    // --- CalculateTargetAlpha ---

    [Fact]
    public void CalculateTargetAlpha_FirstPlayer_ReturnsZero()
    {
        Assert.Equal(0f, SpacingCalculator.CalculateTargetAlpha(0, 5));
    }

    [Fact]
    public void CalculateTargetAlpha_LastPlayer_ReturnsOne()
    {
        Assert.InRange(SpacingCalculator.CalculateTargetAlpha(4, 5), 1f - Tolerance, 1f + Tolerance);
    }

    [Fact]
    public void CalculateTargetAlpha_MiddlePlayer_ReturnsHalf()
    {
        Assert.InRange(SpacingCalculator.CalculateTargetAlpha(1, 3), 0.5f - Tolerance, 0.5f + Tolerance);
    }

    [Fact]
    public void CalculateTargetAlpha_SinglePlayer_ReturnsZero()
    {
        Assert.Equal(0f, SpacingCalculator.CalculateTargetAlpha(0, 1));
    }

    // --- InterpolatePosition ---

    [Fact]
    public void InterpolatePosition_ThreePlayers_MiddleAtCenter()
    {
        var left = (-3f, 0f, 0f);
        var right = (3f, 0f, 0f);

        var result = SpacingCalculator.InterpolatePosition(left, right, 1, 3);

        Assert.InRange(result.x, 0f - Tolerance, 0f + Tolerance);
        Assert.InRange(result.y, 0f - Tolerance, 0f + Tolerance);
    }

    [Fact]
    public void InterpolatePosition_FourPlayers_ExpandsBeyondOriginal()
    {
        var left = (-3f, 0f, 0f);
        var right = (3f, 0f, 0f);

        var first = SpacingCalculator.InterpolatePosition(left, right, 0, 4);
        var last = SpacingCalculator.InterpolatePosition(left, right, 3, 4);

        // With 4 players, the total delta scales by 4/3, so positions expand beyond ±3
        Assert.True(first.x < -3f);
        Assert.True(last.x > 3f);
    }

    [Fact]
    public void InterpolatePosition_FivePlayers_SymmetricAroundCenter()
    {
        var left = (-3f, 0f, 0f);
        var right = (3f, 0f, 0f);

        var first = SpacingCalculator.InterpolatePosition(left, right, 0, 5);
        var last = SpacingCalculator.InterpolatePosition(left, right, 4, 5);
        var mid = SpacingCalculator.InterpolatePosition(left, right, 2, 5);

        Assert.InRange(first.x + last.x, -Tolerance, Tolerance);
        Assert.InRange(mid.x, 0f - Tolerance, 0f + Tolerance);
    }

    [Fact]
    public void InterpolatePosition_ThreePlayers_MatchesOriginalBounds()
    {
        var left = (-3f, 1f, 2f);
        var right = (3f, 1f, 2f);

        var first = SpacingCalculator.InterpolatePosition(left, right, 0, 3);
        var last = SpacingCalculator.InterpolatePosition(left, right, 2, 3);

        // With 3 players, scale is 3/3 = 1, so positions should match original
        Assert.InRange(first.x, -3f - Tolerance, -3f + Tolerance);
        Assert.InRange(last.x, 3f - Tolerance, 3f + Tolerance);
    }
}
