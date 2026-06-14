using FTK_MultiMax_Rework_v2.Logic;
using Xunit;

namespace FTK_MultiMax_Rework_v2.Tests;

public class EnemyExpansionLogicTests
{
    private static readonly string[] Forbidden =
    {
        "mimic", "boss", "scourge", "kraken", "mindlord", "snowqueen", "lavaqueen",
        "lich", "mecha", "demon", "dragon", "seaSerpent", "frostKnight"
    };

    // --- IsForbidden ---

    [Theory]
    [InlineData("goblin", false)]
    [InlineData("skeleton", false)]
    [InlineData("wolf", false)]
    [InlineData("boss_dragon", true)]
    [InlineData("kraken", true)]
    [InlineData("BossLord", true)]
    [InlineData("DemonKnight", true)]
    [InlineData("mindlord_elite", true)]
    [InlineData("snowqueen", true)]
    [InlineData("frostKnight", true)]
    public void IsForbidden_ClassifiesCorrectly(string enemyType, bool expected)
    {
        Assert.Equal(expected, EnemyExpansionLogic.IsForbidden(enemyType, Forbidden));
    }

    [Fact]
    public void IsForbidden_NullOrEmpty_ReturnsFalse()
    {
        Assert.False(EnemyExpansionLogic.IsForbidden(null!, Forbidden));
        Assert.False(EnemyExpansionLogic.IsForbidden("", Forbidden));
        Assert.False(EnemyExpansionLogic.IsForbidden("goblin", null!));
    }

    [Fact]
    public void IsForbidden_CaseInsensitive()
    {
        Assert.True(EnemyExpansionLogic.IsForbidden("BOSS_ELITE", Forbidden));
        Assert.True(EnemyExpansionLogic.IsForbidden("Kraken", Forbidden));
        Assert.True(EnemyExpansionLogic.IsForbidden("DRAGON", Forbidden));
    }

    // --- GetCloneableEnemies ---

    [Fact]
    public void GetCloneableEnemies_FiltersOutForbidden()
    {
        var types = new[] { "goblin", "boss_dragon", "skeleton", "kraken" };
        var result = EnemyExpansionLogic.GetCloneableEnemies(types, Forbidden);

        Assert.Equal(2, result.Count);
        Assert.Contains("goblin", result);
        Assert.Contains("skeleton", result);
    }

    [Fact]
    public void GetCloneableEnemies_AllForbidden_ReturnsEmpty()
    {
        var types = new[] { "boss_dragon", "kraken", "lich" };
        var result = EnemyExpansionLogic.GetCloneableEnemies(types, Forbidden);
        Assert.Empty(result);
    }

    [Fact]
    public void GetCloneableEnemies_NoneAreForbidden_ReturnsAll()
    {
        var types = new[] { "goblin", "skeleton", "wolf" };
        var result = EnemyExpansionLogic.GetCloneableEnemies(types, Forbidden);
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetCloneableEnemies_NullInputs_ReturnsEmpty()
    {
        Assert.Empty(EnemyExpansionLogic.GetCloneableEnemies(null!, Forbidden));
        Assert.Empty(EnemyExpansionLogic.GetCloneableEnemies(new[] { "goblin" }, null!));
    }

    // --- ExpandEnemyTypes ---

    [Fact]
    public void ExpandEnemyTypes_AlreadySufficient_ReturnsSameArray()
    {
        var types = new[] { "goblin", "skeleton", "wolf", "rat" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 4, Forbidden);
        Assert.Equal(types, result);
    }

    [Fact]
    public void ExpandEnemyTypes_ExpandsToPlayerCount()
    {
        var types = new[] { "goblin", "skeleton" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 5, Forbidden);

        Assert.Equal(5, result.Length);
        Assert.Equal("goblin", result[0]);
        Assert.Equal("skeleton", result[1]);
    }

    [Fact]
    public void ExpandEnemyTypes_SkipsForbiddenForCloning()
    {
        var types = new[] { "goblin", "kraken" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 4, Forbidden);

        Assert.Equal(4, result.Length);
        Assert.Equal("goblin", result[0]);
        Assert.Equal("kraken", result[1]);
        // Cloned entries should only be "goblin" (the only cloneable)
        Assert.Equal("goblin", result[2]);
        Assert.Equal("goblin", result[3]);
    }

    [Fact]
    public void ExpandEnemyTypes_AllForbidden_DoesNotExpand()
    {
        var types = new[] { "boss_dragon", "kraken" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 5, Forbidden);
        Assert.Equal(2, result.Length);
    }

    [Fact]
    public void ExpandEnemyTypes_EmptyArray_ReturnsSame()
    {
        var types = Array.Empty<string>();
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 5, Forbidden);
        Assert.Empty(result);
    }

    [Fact]
    public void ExpandEnemyTypes_NullArray_ReturnsNull()
    {
        var result = EnemyExpansionLogic.ExpandEnemyTypes(null!, 5, Forbidden);
        Assert.Null(result);
    }

    [Fact]
    public void ExpandEnemyTypes_PlayerCountLessThanOne_ClampsToOne()
    {
        var types = new[] { "goblin" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 0, Forbidden);
        Assert.Single(result);
    }

    [Fact]
    public void ExpandEnemyTypes_CyclesThroughCloneableEnemies()
    {
        var types = new[] { "goblin", "skeleton", "boss_dragon" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 7, Forbidden);

        Assert.Equal(7, result.Length);
        // Original
        Assert.Equal("goblin", result[0]);
        Assert.Equal("skeleton", result[1]);
        Assert.Equal("boss_dragon", result[2]);
        // Cloned from cloneable: goblin, skeleton cycle
        Assert.Contains(result[3], new[] { "goblin", "skeleton" });
        Assert.Contains(result[4], new[] { "goblin", "skeleton" });
    }

    [Fact]
    public void ExpandEnemyTypes_DefaultForbiddenList_Works()
    {
        var types = new[] { "goblin", "skeleton" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 4);
        Assert.Equal(4, result.Length);
    }

    // --- ExpandEnemyTypesRoundRobin ---

    [Fact]
    public void ExpandEnemyTypesRoundRobin_CyclesCorrectly()
    {
        var types = new[] { "goblin", "skeleton" };
        var result = EnemyExpansionLogic.ExpandEnemyTypesRoundRobin(types, 5);

        Assert.Equal(5, result.Length);
        Assert.Equal("goblin", result[0]);
        Assert.Equal("skeleton", result[1]);
        Assert.Equal("goblin", result[2]);
        Assert.Equal("skeleton", result[3]);
        Assert.Equal("goblin", result[4]);
    }

    [Fact]
    public void ExpandEnemyTypesRoundRobin_SingleEnemy_FillsAll()
    {
        var types = new[] { "goblin" };
        var result = EnemyExpansionLogic.ExpandEnemyTypesRoundRobin(types, 4);

        Assert.Equal(4, result.Length);
        Assert.All(result, e => Assert.Equal("goblin", e));
    }

    [Fact]
    public void ExpandEnemyTypesRoundRobin_NullInput_ReturnsNull()
    {
        Assert.Null(EnemyExpansionLogic.ExpandEnemyTypesRoundRobin(null!, 5));
    }

    [Fact]
    public void ExpandEnemyTypesRoundRobin_EmptyInput_ReturnsSame()
    {
        var types = Array.Empty<string>();
        var result = EnemyExpansionLogic.ExpandEnemyTypesRoundRobin(types, 5);
        Assert.Empty(result);
    }

    [Fact]
    public void ExpandEnemyTypesRoundRobin_PlayerCountZero_ReturnsSame()
    {
        var types = new[] { "goblin" };
        var result = EnemyExpansionLogic.ExpandEnemyTypesRoundRobin(types, 0);
        Assert.Single(result);
    }

    [Fact]
    public void ExpandEnemyTypesRoundRobin_FewerThanOriginal_Truncates()
    {
        var types = new[] { "goblin", "skeleton", "wolf" };
        var result = EnemyExpansionLogic.ExpandEnemyTypesRoundRobin(types, 2);

        Assert.Equal(2, result.Length);
        Assert.Equal("goblin", result[0]);
        Assert.Equal("skeleton", result[1]);
    }

    // --- Edge cases ---

    [Fact]
    public void ExpandEnemyTypes_ThreePlayersThreeEnemies_NoExpansion()
    {
        var types = new[] { "goblin", "skeleton", "wolf" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 3, Forbidden);
        Assert.Equal(3, result.Length);
    }

    [Fact]
    public void ExpandEnemyTypes_MixedForbiddenAndNormal_OnlyClonesNormal()
    {
        var types = new[] { "goblin", "boss_elite", "skeleton" };
        var result = EnemyExpansionLogic.ExpandEnemyTypes(types, 5, Forbidden);

        Assert.Equal(5, result.Length);
        // Original entries preserved
        Assert.Equal("goblin", result[0]);
        Assert.Equal("boss_elite", result[1]);
        Assert.Equal("skeleton", result[2]);
        // Only "goblin" and "skeleton" are cloneable
        Assert.Contains(result[3], new[] { "goblin", "skeleton" });
        Assert.Contains(result[4], new[] { "goblin", "skeleton" });
    }
}
