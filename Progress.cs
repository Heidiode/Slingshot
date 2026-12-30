using System;

namespace Slingshot;

// Only the public properties are saved
internal sealed class Progress
{
    internal const int LastTier = 9;
    private const int LevelsPerTier = 10;
    private const float XpPerPower = 10f;
    private const float BossXpPerPower = 25f;

    public float Xp { get; set; }
    public int Tier { get; set; }

    internal int Level => (int)(Math.Sqrt(Xp) / 10);
    internal int LevelCap => (Tier + 1) * LevelsPerTier;
    internal float XpOfNextLevel => XpOf(Level + 1);
    internal bool CanEvolve => Tier < LastTier && Level >= LevelCap;

    internal static float XpForKill(float enemyPower, bool isBoss) => MathF.Round(enemyPower * (isBoss ? BossXpPerPower : XpPerPower));

    // Returns the experience really added: nothing more once the level cap is reached
    internal float Gain(float xp)
    {
        var before = Xp;
        Xp = Math.Min(Xp + xp, XpOf(LevelCap));
        return Xp - before;
    }

    private static float XpOf(int level) => 100f * level * level;
}
