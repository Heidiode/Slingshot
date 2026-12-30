using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Slingshot;

internal static class ProgressStore
{
    private static string file;
    private static Dictionary<ulong, Progress> byPlayer = new();

    internal static void Load(string path)
    {
        file = path;
        byPlayer = File.Exists(file)
            ? JsonSerializer.Deserialize<Dictionary<ulong, Progress>>(File.ReadAllText(file))
            : new();
    }

    internal static Progress Of(ulong player)
    {
        if (!byPlayer.TryGetValue(player, out var progress)) byPlayer[player] = progress = new Progress();
        return progress;
    }

    // Written next to the real file first, so a crash cannot leave a half-written save
    internal static void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        File.WriteAllText(file + ".tmp", JsonSerializer.Serialize(byPlayer));
        File.Move(file + ".tmp", file, overwrite: true);
    }
}
