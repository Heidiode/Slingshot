using System.Linq;
using VampireCommandFramework;

namespace Slingshot;

[CommandGroup("slingshot")]
internal static class SlingshotCommands
{
    [Command("help", description: "List the slingshot commands")]
    public static void Help(ChatCommandContext ctx)
    {
        ctx.Reply(".slingshot info: your level, tier and experience\n"
            + ".slingshot evolve: evolve your slingshot to its next tier\n"
            + ".slingshot help: this list");
    }

    [Command("info", description: "Show your slingshot level, tier and experience")]
    public static void Info(ChatCommandContext ctx)
    {
        var progress = Slingshot.ProgressOf(Slingshot.Server.EntityManager, ctx.Event.SenderCharacterEntity);

        ctx.Reply($"Slingshot level {progress.Level}, tier {progress.Tier + 1}/{Tiers.All.Length} ({Tiers.All[progress.Tier].Ammo.Name})\n"
            + NextStep(progress));
    }

    private static string NextStep(Progress progress)
    {
        if (progress.CanEvolve) return $"Experience: {progress.Xp:0}, ready to evolve with {Tiers.All[progress.Tier + 1].CostText}";
        if (progress.Level >= progress.LevelCap) return $"Experience: {progress.Xp:0}, maximum level";

        return $"Experience: {progress.Xp:0}/{progress.XpOfNextLevel:0}, {progress.XpOfNextLevel - progress.Xp:0} more for level {progress.Level + 1}";
    }

    [Command("evolve", description: "Evolve your slingshot to its next ammunition")]
    public static void Evolve(ChatCommandContext ctx)
    {
        var entityManager = Slingshot.Server.EntityManager;
        var character = ctx.Event.SenderCharacterEntity;
        var progress = Slingshot.ProgressOf(entityManager, character);

        if (progress.Tier == Progress.LastTier)
        {
            ctx.Reply("Your slingshot is fully evolved");
            return;
        }

        if (!progress.CanEvolve)
        {
            ctx.Reply($"Your slingshot is level {progress.Level}, it evolves at level {progress.LevelCap}");
            return;
        }

        var next = Tiers.All[progress.Tier + 1];
        if (!next.Cost.All(cost => Slingshot.HasItems(entityManager, character, cost.Item, cost.Amount)))
        {
            ctx.Reply($"To evolve, your slingshot needs {next.CostText}");
            return;
        }

        foreach (var cost in next.Cost) Slingshot.TryTakeItems(entityManager, character, cost.Item, cost.Amount);
        progress.Tier++;
        ProgressStore.Save();
        ctx.Reply($"Your slingshot evolved! It now shoots {next.Ammo.Name}. Switch weapons once to feel its new power");
    }
}
