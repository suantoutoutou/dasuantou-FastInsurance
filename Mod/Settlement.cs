using System.Reflection;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Servers;

namespace Suantou.FastInsurance;

// Fika 3.0.0 may skip the next trader's package when it removes an empty one.
// Have Fika finish its own exclusion list. Never guess which player took an item.
internal sealed class Settlement(Func<MongoId, List<Insurance>?> readQueue,
    Action<MongoId, MongoId[]> remove, Action<string> warn)
{
    [ThreadStatic] private static bool retrying;

    internal void Finish(MongoId session, MongoId[] excluded)
    {
        if (retrying || excluded.Length == 0) return;
        try
        {
            retrying = true;
            var ids = excluded.ToHashSet();
            var previous = int.MaxValue;
            while (readQueue(session) is { Count: > 0 } queue)
            {
                var remaining = queue.SelectMany(p => p.Items ?? []).Select(i => i.Id).Where(ids.Contains).ToArray();
                if (remaining.Length == 0) return;
                if (remaining.Length >= previous)
                {
                    warn("Fika could not finish insurance cleanup. Check the affected return.");
                    break;
                }
                previous = remaining.Length;
                remove(session, remaining);
            }
        }
        catch (Exception error)
        {
            warn("Fika insurance recheck failed. " + error.Message);
        }
        finally { retrying = false; }
    }

    internal static Settlement Install(Assembly fika, IServiceProvider services, SaveServer saves, Action<string> warn)
    {
        var type = fika.GetType("FikaServer.Services.InsuranceService", throwOnError: true)!;
        var service = services.GetService(type) ?? throw new InvalidOperationException("Missing Fika InsuranceService.");
        const string name = "RemoveItemsFromInsurance";
        var method = type.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance,
            [typeof(MongoId), typeof(MongoId[])]) ?? throw new MissingMethodException(type.FullName, name);
        var patch = new SettlementPatch(method);
        patch.Enable();
        if (!patch.IsActive) throw new InvalidOperationException("Cannot recheck Fika settlement.");
        var remove = method.CreateDelegate<Action<MongoId, MongoId[]>>(service);
        return new(id => saves.GetProfile(id)?.InsuranceList, remove, warn);
    }
}

[IgnoreAutoPatch]
public sealed class SettlementPatch(MethodInfo target) : AbstractPatch("com.suantou.fastinsurance.settlement")
{
    internal static volatile Settlement? Active;
    protected override MethodBase GetTargetMethod() => target;

    [PatchPostfix]
    public static void AfterRemoval(MongoId __0, MongoId[] __1) => Active?.Finish(__0, __1);
}
