using System.Text.Json;
using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Spt.Config;

namespace Suantou.FastInsurance;

internal sealed record Settings(bool Enabled, int ReturnDelaySeconds, int CheckIntervalSeconds, bool DisableSimulatedTheft)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true
    };

    internal static Settings Parse(string json)
    {
        var cfg = JsonSerializer.Deserialize<Settings>(json, Options)
            ?? throw new InvalidDataException("Empty config.json");
        if (cfg.ReturnDelaySeconds is < 30 or > 86400)
            throw new InvalidDataException("ReturnDelaySeconds must be 30..86400.");
        if (cfg.CheckIntervalSeconds is < 1 or > 600 || cfg.CheckIntervalSeconds > cfg.ReturnDelaySeconds)
            throw new InvalidDataException("CheckIntervalSeconds must be 1..600 and no longer than the delay.");
        return cfg;
    }

    internal void Apply(InsuranceConfig config)
    {
        if (!Enabled) return;
        config.ReturnTimeOverrideSeconds = ReturnDelaySeconds;
        config.RunIntervalSeconds = CheckIntervalSeconds;
        if (DisableSimulatedTheft) config.SimulateItemsBeingTaken = false;
    }

    // SpecialServer 1.4.0 defaults both switches to true when omitted.
    private sealed record Legacy(bool Enabled = true, Protection? DeathProtection = null);
    private sealed record Protection(bool Enabled = true);

    internal static bool LegacyEnabled(string json)
    {
        var legacy = JsonSerializer.Deserialize<Legacy>(json, new JsonSerializerOptions
        {
            ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true,
            PropertyNameCaseInsensitive = true, AllowDuplicateProperties = false
        }) ?? throw new InvalidDataException("Cannot check SpecialServer config.");
        return legacy.Enabled && legacy.DeathProtection?.Enabled != false;
    }
}
