using VampireCommandFramework;

namespace BombMod;

// Test helpers, remove before release
internal static class BombCommands
{
    [Command("giveammo", description: "Give yourself stones and bombs")]
    public static void GiveAmmo(ChatCommandContext ctx, int amount = 5)
    {
        Slingshot.GameManager.TryAddInventoryItem(ctx.Event.SenderCharacterEntity, Slingshot.Stone.Item, amount);
        Slingshot.GameManager.TryAddInventoryItem(ctx.Event.SenderCharacterEntity, Slingshot.Bomb.Item, amount);
    }

    [Command("giveweapon", description: "Give yourself the slingshot")]
    public static void GiveWeapon(ChatCommandContext ctx)
    {
        Slingshot.GameManager.TryAddInventoryItem(ctx.Event.SenderCharacterEntity, Slingshot.Weapon, 1);
    }
}