using System;
using System.IO;
using System.Text.Json;
using Slingshot;
using Xunit;

public sealed class ProgressStoreTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private string File => Path.Combine(folder, "progress.json");

    public void Dispose()
    {
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    [Fact]
    public void Progress_survives_a_restart()
    {
        ProgressStore.Load(File);
        var progress = ProgressStore.Of(76561190000000001);
        progress.Tier = 2;
        progress.Xp = 45_000f;
        ProgressStore.Save();

        ProgressStore.Load(File);

        Assert.Equal(2, ProgressStore.Of(76561190000000001).Tier);
        Assert.Equal(45_000f, ProgressStore.Of(76561190000000001).Xp);
    }

    [Fact]
    public void Players_do_not_share_progress()
    {
        ProgressStore.Load(File);
        ProgressStore.Of(1).Gain(500f);

        Assert.Equal(0f, ProgressStore.Of(2).Xp);
    }

    [Fact]
    public void Broken_file_is_reported_and_left_untouched()
    {
        Directory.CreateDirectory(folder);
        System.IO.File.WriteAllText(File, "{ broken");

        Assert.Throws<JsonException>(() => ProgressStore.Load(File));
        Assert.Equal("{ broken", System.IO.File.ReadAllText(File));
    }
}
