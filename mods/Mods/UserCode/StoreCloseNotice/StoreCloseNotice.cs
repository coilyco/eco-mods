// StoreCloseNotice (COI-4686): tells a shop owner, and the server log, when their store closes by itself.
// The game closes a store whose owners can no longer use its selected bank account, which happens when a claim's
// owners change. It says so only in mail, and it can also switch a store off with no message at all when the
// account is cleared. This watcher checks every store on a timer, so it sees both. A store its owner closed by hand,
// with an account the owners can use, is logged but not messaged.
namespace Eco.Mods.StoreCloseNotice
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.Components.Store;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Systems.Messaging.Notifications;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Services;

    public class StoreCloseNoticePlugin : IModKitPlugin, IInitializablePlugin
    {
        static readonly TimeSpan Every = TimeSpan.FromSeconds(30);
        readonly Dictionary<Guid, bool> wasOpen = new();

        public string GetCategory() => Localizer.DoStr("Mods");
        public string GetStatus() => $"watching {wasOpen.Count} stores";
        public override string ToString() => "StoreCloseNotice";

        public void Initialize(TimedTask timer) => Task.Run(Loop);

        async Task Loop()
        {
            using var tick = new PeriodicTimer(Every);
            while (await tick.WaitForNextTickAsync())
            {
                try { Check(); }
                catch (Exception e) { Log.WriteErrorLineLocStr($"[StoreCloseNotice] check failed: {e}"); }
            }
        }

        void Check()
        {
            var seen = new HashSet<Guid>();
            foreach (var obj in ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
            {
                if (obj.IsDestroyed || !obj.TryGetComponent<StoreComponent>(out var store)) continue;
                seen.Add(obj.ObjectID);
                var open = store.OnOff.On;
                if (wasOpen.TryGetValue(obj.ObjectID, out var before) && before && !open) Closed(obj, store);
                wasOpen[obj.ObjectID] = open;
            }
            foreach (var gone in wasOpen.Keys.Where(k => !seen.Contains(k)).ToList()) wasOpen.Remove(gone);
        }

        static void Closed(WorldObject obj, StoreComponent store)
        {
            var owners = obj.Owners;
            var deed = obj.GetComponent<AuthComponent>()?.Deed?.Name ?? "no deed";
            var account = store.BankAccount;
            string? cause =
                account == null ? "its bank account was cleared, which happens when the owners of its claim change"
                : owners != null && !account.CanAnyAccess(owners) ? $"its owners can't use its bank account, {account.Name}"
                : null;

            Log.WriteLine(Localizer.DoStr($"[StoreCloseNotice] {obj.Name} at {obj.Position3i} on {deed}, owners {owners?.Name ?? "none"}, account {account?.Name ?? "none"}: closed, {cause ?? "account usable, likely closed by hand"}"));
            if (cause == null || owners == null) return;

            NotificationManager.ServerMessageToAlias(
                Localizer.DoStr($"{obj.Name} closed by itself: {cause}. To reopen it, open the store, choose a bank account you can use and a currency, then switch it back on."),
                owners, NotificationCategory.YourTrades, NotificationStyle.Chat, forceTemporary: false);
        }
    }
}
