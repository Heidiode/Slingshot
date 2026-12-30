using System.Linq;
using VampireCommandFramework;

namespace Slingshot;

[CommandGroup("slingshot")]
internal static class SlingshotCommands
{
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
            ctx.Reply($"To evolve, your slingshot needs {string.Join(", ", next.Cost.Select(cost => $"{cost.Amount} {cost.Name}"))}");
            return;
        }

        foreach (var cost in next.Cost) Slingshot.TryTakeItems(entityManager, character, cost.Item, cost.Amount);
        progress.Tier++;
        ProgressStore.Save();
        ctx.Reply($"Your slingshot evolved! It now shoots {next.Ammo.Name}. Switch weapons once to feel its new power");
    }
}
