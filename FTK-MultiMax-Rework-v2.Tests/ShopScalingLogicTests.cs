using FTK_MultiMax_Rework_v2.Logic;
using Xunit;

namespace FTK_MultiMax_Rework_v2.Tests;

public class ShopScalingLogicTests
{
    // --- CalculateScaledStock ---

    [Theory]
    [InlineData(3, 3, 3)]   // 3 players → no change
    [InlineData(3, 2, 3)]   // 2 players → no change
    [InlineData(3, 4, 4)]   // 4 players → +1
    [InlineData(3, 5, 5)]   // 5 players → +2
    [InlineData(2, 4, 3)]   // base 2, 4 players → +1
    [InlineData(2, 5, 4)]   // base 2, 5 players → +2
    [InlineData(1, 5, 3)]   // base 1, 5 players → +2
    [InlineData(0, 5, 2)]   // base 0, 5 players → +2
    public void CalculateScaledStock_ReturnsExpected(int baseStock, int playerCount, int expected)
    {
        Assert.Equal(expected, ShopScalingLogic.CalculateScaledStock(baseStock, playerCount));
    }

    [Fact]
    public void CalculateScaledStock_NegativeResult_ClampsToZero()
    {
        // Very unlikely in practice but test the floor
        Assert.Equal(0, ShopScalingLogic.CalculateScaledStock(-5, 4));
    }

    // --- CalculateScaledCurrentStock ---

    [Fact]
    public void CalculateScaledCurrentStock_ThreeOrFewerPlayers_NoChange()
    {
        Assert.Equal(3, ShopScalingLogic.CalculateScaledCurrentStock(3, 5, 3));
        Assert.Equal(2, ShopScalingLogic.CalculateScaledCurrentStock(2, 5, 2));
    }

    [Fact]
    public void CalculateScaledCurrentStock_CurrentIsOne_NoChange()
    {
        // Items with qty=1 are not scaled per the shop logic
        Assert.Equal(1, ShopScalingLogic.CalculateScaledCurrentStock(1, 5, 5));
    }

    [Theory]
    [InlineData(3, 5, 4, 4)]   // current=3, max=5, 4 players → 3+1=4
    [InlineData(3, 5, 5, 5)]   // current=3, max=5, 5 players → 3+2=5
    [InlineData(2, 3, 4, 3)]   // current=2, max=3, 4 players → 2+1=3
    [InlineData(2, 3, 5, 3)]   // current=2, max=3, 5 players → min(4,3)=3
    public void CalculateScaledCurrentStock_ScalesCorrectly(int current, int newMax, int playerCount, int expected)
    {
        Assert.Equal(expected, ShopScalingLogic.CalculateScaledCurrentStock(current, newMax, playerCount));
    }

    [Fact]
    public void CalculateScaledCurrentStock_ClampsToNewMaxStock()
    {
        // current=4, newMax=3, 4 players → delta=1, result=5 → clamped to 3
        Assert.Equal(3, ShopScalingLogic.CalculateScaledCurrentStock(4, 3, 4));
    }

    [Fact]
    public void CalculateScaledCurrentStock_NegativeResult_ClampsToZero()
    {
        Assert.Equal(0, ShopScalingLogic.CalculateScaledCurrentStock(-5, 3, 4));
    }

    // --- ScaleShopInventory ---

    [Fact]
    public void ScaleShopInventory_ThreeOrFewerPlayers_NoChange()
    {
        var baseStock = new Dictionary<string, int> { { "Godsbeard", 3 }, { "Panax", 2 } };
        var currentStock = new Dictionary<string, int> { { "Godsbeard", 3 }, { "Panax", 2 } };

        var result = ShopScalingLogic.ScaleShopInventory(baseStock, currentStock, 3);

        Assert.Equal(3, result["Godsbeard"]);
        Assert.Equal(2, result["Panax"]);
    }

    [Fact]
    public void ScaleShopInventory_FourPlayers_ScalesUp()
    {
        var baseStock = new Dictionary<string, int> { { "Godsbeard", 3 }, { "Panax", 2 } };
        var currentStock = new Dictionary<string, int> { { "Godsbeard", 3 }, { "Panax", 2 } };

        var result = ShopScalingLogic.ScaleShopInventory(baseStock, currentStock, 4);

        Assert.Equal(4, result["Godsbeard"]);
        Assert.Equal(3, result["Panax"]);
    }

    [Fact]
    public void ScaleShopInventory_FivePlayers_ScalesUp()
    {
        var baseStock = new Dictionary<string, int> { { "Godsbeard", 3 } };
        var currentStock = new Dictionary<string, int> { { "Godsbeard", 3 } };

        var result = ShopScalingLogic.ScaleShopInventory(baseStock, currentStock, 5);

        Assert.Equal(5, result["Godsbeard"]);
    }

    [Fact]
    public void ScaleShopInventory_NullBaseStock_ReturnsCurrentOrEmpty()
    {
        var current = new Dictionary<string, int> { { "Godsbeard", 3 } };
        var result = ShopScalingLogic.ScaleShopInventory(null!, current, 5);
        Assert.Equal(3, result["Godsbeard"]);
    }

    [Fact]
    public void ScaleShopInventory_NullCurrentStock_CreatesNew()
    {
        var baseStock = new Dictionary<string, int> { { "Godsbeard", 3 } };
        var result = ShopScalingLogic.ScaleShopInventory(baseStock, null, 5);
        Assert.True(result.ContainsKey("Godsbeard"));
    }

    // --- CalculateScaledXP ---

    [Theory]
    [InlineData(100, 1.0f, 3, 100)]
    [InlineData(100, 1.0f, 4, 150)]
    [InlineData(100, 1.0f, 5, 150)]
    [InlineData(100, 1.5f, 4, 225)]
    [InlineData(200, 0.5f, 4, 150)]
    [InlineData(50, 2.0f, 3, 100)]
    public void CalculateScaledXP_ReturnsExpected(int baseXP, float modifier, int players, int expected)
    {
        Assert.Equal(expected, ShopScalingLogic.CalculateScaledXP(baseXP, modifier, players));
    }

    // --- CalculateScaledGold ---

    [Theory]
    [InlineData(100, 1.0f, 3, 100)]
    [InlineData(100, 1.0f, 4, 150)]
    [InlineData(100, 1.0f, 5, 150)]
    [InlineData(100, 2.0f, 4, 300)]
    [InlineData(50, 1.0f, 3, 50)]
    public void CalculateScaledGold_ReturnsExpected(int baseGold, float modifier, int players, int expected)
    {
        Assert.Equal(expected, ShopScalingLogic.CalculateScaledGold(baseGold, modifier, players));
    }

    [Fact]
    public void CalculateScaledXP_ZeroBase_ReturnsZero()
    {
        Assert.Equal(0, ShopScalingLogic.CalculateScaledXP(0, 1.0f, 5));
    }

    [Fact]
    public void CalculateScaledGold_ZeroModifier_ReturnsZero()
    {
        Assert.Equal(0, ShopScalingLogic.CalculateScaledGold(100, 0f, 5));
    }
}
