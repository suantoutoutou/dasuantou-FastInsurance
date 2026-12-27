using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Models.Spt.Config;

namespace Suantou.FastInsurance;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 5)]
public sealed class Server(ISptLogger<Server> log, InsuranceConfig insurance, IServiceProvider services, SaveServer saves) : IOnLoad
{
    private const string Tag = "[Suantou.FastInsurance] ";
    private static string ReadConfig(Assembly mod) => File.ReadAllText(Path.Combine(
        Path.GetDirectoryName(mod.Location) ?? throw new InvalidDataException("Missing mod directory."), "config.json"));
    private void Warn(string text) => log.Warning(Tag + text);

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var original = (insurance.ReturnTimeOverrideSeconds, insurance.RunIntervalSeconds, insurance.SimulateItemsBeingTaken);
        try
        {
            var settings = Settings.Parse(ReadConfig(typeof(Server).Assembly));
            if (!settings.Enabled)
            {
                log.Info(Tag + "Disabled.");
                return Task.CompletedTask;
            }

            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            Assembly? Find(string name) => assemblies.SingleOrDefault(a =>
                string.Equals(a.GetName().Name, name, StringComparison.OrdinalIgnoreCase));
            if (Find("Suantou.SpecialServer") is { } legacy && Settings.LegacyEnabled(ReadConfig(legacy)))
            {
                Warn("Skipped. SpecialServer already controls insurance. Set its DeathProtection.Enabled to false first.");
                return Task.CompletedTask;
            }

            var fika = Find("FikaServer");
            if (fika != null)
            {
                var guard = DeliveryGuard.Bind(fika, services, Warn);
                var patch = new ReturnPatch();
                patch.Enable();
                if (!patch.IsActive) throw new InvalidOperationException("Cannot guard Fika delivery.");
                SettlementPatch.Active = Settlement.Install(fika, services, saves, Warn);
                ReturnPatch.Guard = guard;
            }
            settings.Apply(insurance);
            log.Success(Tag + $"Active. Delay={settings.ReturnDelaySeconds}s, scan={settings.CheckIntervalSeconds}s, " +
                $"simulated theft={insurance.SimulateItemsBeingTaken}, Fika guard={fika != null}.");
        }
        catch (Exception error)
        {
            (insurance.ReturnTimeOverrideSeconds, insurance.RunIntervalSeconds, insurance.SimulateItemsBeingTaken) = original;
            ReturnPatch.Guard = null;
            SettlementPatch.Active = null;
            Warn("Not activated. " + error.Message);
        }
        return Task.CompletedTask;
    }
}

