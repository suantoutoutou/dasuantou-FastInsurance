using System.Text.Json;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Utils.Json;
using Suantou.FastInsurance;

// Guard against accidentally requiring only the original patch release.
var releaseMetadata = new Suantou.FastInsurance.Metadata();
foreach (var target in new[] { "5.0.0", "5.0.1" })
    if (!releaseMetadata.SptVersion.IsSatisfied(new SemanticVersioning.Version(target), true))
        throw new InvalidDataException($"Expected SPT {target} to be supported");
foreach (var target in new[] { "4.1.7", "5.1.0" })
    if (releaseMetadata.SptVersion.IsSatisfied(new SemanticVersioning.Version(target), true))
        throw new InvalidDataException($"Unexpected SPT {target} compatibility");


int passed = 0;
void Check(bool ok, string reason)
{
    if (!ok) throw new InvalidDataException(reason);
    passed++;
}
void Reject(string text)
{
    try { Settings.Parse(text); }
    catch (Exception e) when (e is JsonException or InvalidDataException) { passed++; return; }
    throw new Exception("Unexpectedly accepted " + text);
}

var json = new JsonUtil([new SptJsonConverterRegistrator()]);
var raw = File.ReadAllText(Path.Combine(args[1], "config.json"));
var cfg = Settings.Parse(raw);
Check(cfg == new Settings(true, 30, 10, true), "preset");
var insurance = json.DeserializeFromFile<InsuranceConfig>(Path.Combine(args[0], "configs", "insurance.json"))!;
var storage = insurance.StorageTimeOverrideSeconds;
var chances = insurance.ReturnChancePercent.ToArray();
insurance.ReturnTimeOverrideSeconds = 551;
insurance.RunIntervalSeconds = 203;
insurance.SimulateItemsBeingTaken = true;
(cfg with { Enabled = false }).Apply(insurance);
Check(insurance.ReturnTimeOverrideSeconds == 551 && insurance.RunIntervalSeconds == 203
    && insurance.SimulateItemsBeingTaken, "off");
(cfg with { DisableSimulatedTheft = false }).Apply(insurance);
Check(insurance.SimulateItemsBeingTaken, "respect original enabled setting");
cfg.Apply(insurance);
Check(!insurance.SimulateItemsBeingTaken && insurance.ReturnTimeOverrideSeconds == 30
    && insurance.RunIntervalSeconds == 10, "timing and theft");
(cfg with { DisableSimulatedTheft = false }).Apply(insurance);
Check(!insurance.SimulateItemsBeingTaken, "respect original disabled setting");
Check(insurance.StorageTimeOverrideSeconds == storage && chances.SequenceEqual(insurance.ReturnChancePercent), "other properties");

Reject("{}");
Reject("null");
Reject(raw.Replace("30", "29"));
Reject(raw.Replace("30", "86401"));
Reject(raw.Replace("10", "0"));
Reject(raw.Replace("10", "31"));
Reject(raw.Replace("30", "86400").Replace("10", "601"));
Reject(raw.Replace("Enabled", "Typo"));
Reject(raw.Replace("{", "{\"Enabled\":false,"));
Check(Settings.Parse(raw.Replace("30", "86400").Replace("10", "600")).CheckIntervalSeconds == 600, "upper bounds");
Check(Settings.LegacyEnabled("{}"), "legacy defaults");
Check(Settings.LegacyEnabled("""{"Enabled":true,"DeathProtection":{"Mode":"FastInsuredReturn"}}"""), "legacy conflict");
Check(!Settings.LegacyEnabled("""{"Enabled":false}"""), "legacy master disabled");
Check(!Settings.LegacyEnabled("""{"deathprotection":{"enabled":false}}"""), "legacy split");

var player = new MongoId();
var other = new MongoId();
var match = new MongoId();
var playing = true;
var settling = true;
var unavailable = false;
int warnings = 0;
var gate = new DeliveryGuard(id => playing && id == player ? match : (MongoId?)null, id =>
{
    if (unavailable) throw new InvalidOperationException();
    return settling && id == player ? match : (MongoId?)null;
}, _ => warnings++);
Check(!gate.CanDeliver(player) && gate.CanDeliver(other), "player scope");
playing = false;
Check(!gate.CanDeliver(player), "left before settlement");
settling = false;
Check(gate.CanDeliver(player), "completed");
unavailable = true;
Check(!gate.CanDeliver(player) && !gate.CanDeliver(player) && warnings == 1, "lookup failures");
unavailable = false;
Check(gate.CanDeliver(player), "lookup recovery");
ReturnPatch.Guard = gate;
playing = true;
Check(!ReturnPatch.BeforeScan(player), "hook");
ReturnPatch.Guard = null;
Check(ReturnPatch.BeforeScan(player), "inert hook");

var removed = new MongoId();
var skipped = new MongoId();
var keep = new MongoId();
var pkg = new Insurance { Items = [new() { Id = skipped }, new() { Id = keep }] };
int called = 0;
Settlement? retry = null;
retry = new Settlement(id => id == player ? [pkg] : null, (id, ids) =>
{
    called++;
    retry!.Finish(id, ids);
    if (id != player || !ids.SequenceEqual([skipped])) throw new Exception("out of scope");
    pkg.Items.RemoveAll(i => ids.Contains(i.Id));
}, _ => warnings++);
retry.Finish(other, [skipped]);
retry.Finish(player, [removed]);
Check(called == 0, "unrelated exclusions");
retry.Finish(player, [removed, skipped]);
Check(called == 1 && warnings == 1 && pkg.Items.Single().Id == keep, "only residual IDs");
var noProgress = new Settlement(_ => [pkg], (_, _) => called++, _ => warnings++);
noProgress.Finish(player, [keep]);
Check(called == 2 && warnings == 2, "bounded retries");
Check(!typeof(Metadata).Assembly.GetReferencedAssemblies().Any(a =>
    a.Name!.Contains("Fika") || a.Name.Contains("SpecialServer")), "standalone references");
Console.WriteLine($"PASS {passed} checks. Defaults, validation, legacy handling, Fika gating, settlement and dependencies.");

