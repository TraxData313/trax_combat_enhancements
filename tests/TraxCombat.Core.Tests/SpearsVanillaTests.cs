using System;
using TraxCombat.Core;

namespace TraxCombat.Core.Tests;

/// <summary>Toni 2026-12-02: "the troops overuse their spears even when 1:1" - the spear preference off, the game's own weapon choice
/// (format 32 moves an older file's true once).</summary>
public class SpearsVanillaTests
{
    private static double Shipped(ParamDef p) => p == SettingsSchema.SpearPreferenceEnabled ? 0 : p.Default;

    [Theory]
    [InlineData(25)]
    [InlineData(31)]
    public void Format_32_turns_the_spear_preference_off_once(int from)
    {
        Assert.Equal(32, ConfigFile.FormatVersion);
        var read = ConfigFile.Read("{ \"ConfigVersion\": " + from + ", \"SpearPreferenceEnabled\": true }");
        var notes = ConfigFile.Migrate(read, Shipped);
        Assert.Equal(0, read.Values["SpearPreferenceEnabled"], 9);
        Assert.Contains(notes, n => n.StartsWith("SpearPreferenceEnabled: true → false (format " + from + " → 32, the old default; Toni", StringComparison.Ordinal));
    }

    [Fact]
    public void A_format_32_file_keeps_his_true()
    {
        var read = ConfigFile.Read("{ \"ConfigVersion\": 32, \"SpearPreferenceEnabled\": true }");
        var notes = ConfigFile.Migrate(read, Shipped);
        Assert.Equal(1, read.Values["SpearPreferenceEnabled"], 9);
        Assert.DoesNotContain(notes, n => n.StartsWith("SpearPreferenceEnabled", StringComparison.Ordinal));
    }
}
