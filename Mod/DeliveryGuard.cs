using System.Reflection;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Models.Common;

namespace Suantou.FastInsurance;

internal sealed class DeliveryGuard(Func<MongoId, MongoId?> inRaid, Func<MongoId, MongoId?> pending,
    Action<string> warn)
{
    private int warned;

    // Do not reference Fika assemblies at build time. Resolve both services before changing timing.
    internal static DeliveryGuard Bind(Assembly fika, IServiceProvider services, Action<string> warn)
    {
        Func<MongoId, MongoId?> Lookup(string name, string method)
        {
            var type = fika.GetType("FikaServer.Services." + name, throwOnError: true)!;
            var target = services.GetService(type)
                ?? throw new InvalidOperationException("Missing Fika " + name);
            var info = type.GetMethod(method, BindingFlags.Public | BindingFlags.Instance, [typeof(MongoId)])
                ?? throw new MissingMethodException(type.FullName, method);
            return info.CreateDelegate<Func<MongoId, MongoId?>>(target);
        }

        return new(Lookup("MatchService", "GetMatchIdByPlayer"),
            Lookup("InsuranceService", "GetMatchId"), warn);
    }

    internal bool CanDeliver(MongoId session)
    {
        try
        {
            // A dead player can leave the lobby before Fika removes gear extracted by others.
            return !inRaid(session).HasValue && !pending(session).HasValue;
        }
        catch (Exception error)
        {
            if (Interlocked.Exchange(ref warned, 1) == 0)
                warn("Fika lookup failed. Deferring affected returns and retrying next scan. " + error.Message);
            return false;
        }
    }
}

[IgnoreAutoPatch]
public sealed class ReturnPatch() : AbstractPatch("com.suantou.fastinsurance.delivery")
{
    internal static volatile DeliveryGuard? Guard;
    protected override MethodBase? GetTargetMethod() =>
        typeof(InsuranceController).GetMethod(nameof(InsuranceController.ProcessReturnByProfile), [typeof(MongoId)]);

    // Skip the whole scan while Fika may still change this player's insurance list.
    [PatchPrefix]
    public static bool BeforeScan(MongoId sessionId) => Guard?.CanDeliver(sessionId) ?? true;
}
