using Slingshot;
using Xunit;

public class ProgressTests
{
    [Theory]
    [InlineData(0f, 0)]
    [InlineData(99f, 0)]
    [InlineData(100f, 1)]
    [InlineData(39_999f, 19)]
    [InlineData(40_000f, 20)]
    [InlineData(1_000_000f, 100)]
    public void Level_follows_the_experience_curve(float xp, int level)
    {
        Assert.Equal(level, new Progress { Xp = xp }.Level);
    }

    [Fact]
    public void Every_tier_stops_at_its_last_level_until_the_slingshot_evolves()
    {
        for (var tier = 0; tier <= Progress.LastTier; tier++)
        {
            var progress = new Progress { Tier = tier };
            progress.Gain(5_000_000f);

            Assert.Equal((tier + 1) * 10, progress.Level);
        }
    }

    [Fact]
    public void Gain_returns_only_the_experience_really_added()
    {
        var progress = new Progress { Xp = 9_900f };

        Assert.Equal(100f, progress.Gain(270f));
        Assert.Equal(0f, progress.Gain(270f));
    }

    [Fact]
    public void Slingshot_cannot_evolve_before_the_last_level_of_its_tier()
    {
        var progress = new Progress { Xp = 9_999f };

        Assert.False(progress.CanEvolve);
    }

    [Fact]
    public void Evolving_unlocks_the_next_levels()
    {
        var progress = new Progress { Xp = 10_000f };
        Assert.True(progress.CanEvolve);

        progress.Tier++;

        Assert.False(progress.CanEvolve);
        Assert.Equal(270f, progress.Gain(270f));
    }

    [Fact]
    public void Last_tier_cannot_evolve()
    {
        var progress = new Progress { Tier = Progress.LastTier, Xp = 1_000_000f };

        Assert.False(progress.CanEvolve);
    }

    [Theory]
    [InlineData(0f, 100f)]
    [InlineData(100f, 400f)]
    [InlineData(20_100f, 22_500f)]
    [InlineData(39_999f, 40_000f)]
    public void Next_level_experience_is_the_total_to_reach(float xp, float next)
    {
        Assert.Equal(next, new Progress { Xp = xp }.XpOfNextLevel);
    }

    [Theory]
    [InlineData(false, 273f)]
    [InlineData(true, 683f)]
    public void Kill_experience_follows_the_enemy_power(bool isBoss, float xp)
    {
        Assert.Equal(xp, Progress.XpForKill(27.31f, isBoss));
    }
}
