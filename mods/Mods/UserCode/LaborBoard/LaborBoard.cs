// LaborBoard (COI-5310): two read-only chat commands so players can find work and towns without asking in Discord.
// /labor lists the open work orders that still need labour, nearest first, with each required skill and its level.
// The game's refusal at the table names the missing skill but not its level, so the level shows
// here before anyone walks to the table. /towns lists towns with the specialties their citizens hold, and with a
// specialty argument it splits towns into have and lack and names who holds it. Nothing here writes world state.
namespace Eco.Mods.LaborBoard
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Numerics;
    using System.Text;
    using Eco.Core.Systems;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Settlements;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.IoC;
    using Eco.Shared.Localization;
    using Eco.Shared.Voxel;

    [ChatCommandHandler]
    public static class LaborBoardCommands
    {
        const int MaxRows = 40;

        [ChatCommand("Open work orders that still need labour, nearest first, with the skill level each needs.")]
        public static void Labor(User user) => Show(user, LaborText(user));

        // Split from the command so a boot-only probe can read the same text with no client attached.
        public static (string Title, string Body) LaborText(User user)
        {
            var here = user.Position;
            var towns = Towns().ToList();
            var rows = new List<(float Dist, string Line)>();

            foreach (var obj in ServiceHolder<IWorldObjectManager>.Obj.All.ToList())
            {
                if (obj.IsDestroyed || !obj.TryGetComponent<CraftingComponent>(out var crafting)) continue;
                foreach (var order in crafting.WorkOrders.ToList())
                {
                    var left = order.LaborFullCost - order.LaborPerformed;
                    if (order.Finished || order.Recipe == null || left < 1f) continue;
                    var dist = World.WrappedDistance(here, obj.Position);
                    var skills = order.Recipe.RequiredSkills ?? Array.Empty<RequiresSkillAttribute>();
                    var need = skills.Length == 0 ? "no skill" : string.Join(", ", skills.Select(s =>
                        $"{s.SkillItem?.DisplayName.NotTranslated ?? s.SkillType.Name} {s.Level}{(s.IsMet(user) ? "" : " (you lack it)")}"));
                    rows.Add((dist, $"{Trim(order.Recipe.DisplayName.NotTranslated)} at {obj.Name}, owner {order.Owner?.Name ?? "none"}, " +
                        $"{left:0} labour left, needs {need}, {dist:0}m away{NearTown(obj.Position, towns)}"));
                }
            }

            var text = new StringBuilder();
            if (rows.Count == 0) text.AppendLine("No work order is waiting on labour right now.");
            foreach (var row in rows.OrderBy(r => r.Dist).Take(MaxRows)) text.AppendLine(row.Line);
            if (rows.Count > MaxRows) text.AppendLine($"...and {rows.Count - MaxRows} more further away.");
            return ($"Labour wanted ({rows.Count})", text.ToString());
        }

        [ChatCommand("Towns by distance with their citizens' specialties. Add a specialty, like /towns cooking, to see who has one and who lacks it.")]
        public static void Towns(User user, string specialty = "") => Show(user, TownsText(user, specialty));

        public static (string Title, string Body) TownsText(User user, string specialty = "")
        {
            var here = user.Position;
            var towns = Towns().OrderBy(t => World.WrappedDistance(here, Pos(t))).ToList();
            var text = new StringBuilder();

            if (string.IsNullOrWhiteSpace(specialty))
            {
                if (towns.Count == 0) text.AppendLine("No towns yet.");
                foreach (var town in towns)
                {
                    var held = Citizens(town).SelectMany(Specialties).Select(s => s.DisplayName.NotTranslated).Distinct().OrderBy(n => n);
                    text.AppendLine($"{town.Name}, {World.WrappedDistance(here, Pos(town)):0}m away, {Citizens(town).Count()} citizens: {string.Join(", ", held).OrNone()}");
                }
                return ("Towns", text.ToString());
            }

            var match = SpecialtyNamed(specialty);
            if (match == null)
                return ("Towns", $"No specialty matches \"{specialty}\". Try a name from your skills menu, like cooking or farming.");
            var name = match.DisplayName.NotTranslated;
            bool Holds(User u) => u.Skillset.GetSkill(match.GetType()) is { Level: > 0 };

            text.AppendLine($"Towns with a {name}:");
            foreach (var town in towns.Where(t => Citizens(t).Any(Holds)))
                text.AppendLine($"  {town.Name}, {World.WrappedDistance(here, Pos(town)):0}m away");
            text.AppendLine($"Towns with no {name}:");
            foreach (var town in towns.Where(t => !Citizens(t).Any(Holds)))
                text.AppendLine($"  {town.Name}, {World.WrappedDistance(here, Pos(town)):0}m away, {Citizens(town).Count()} citizens");
            text.AppendLine($"Players who hold {name}:");
            foreach (var holder in UserManager.Users.Where(Holds).OrderBy(u => u.Name))
            {
                var home = towns.Where(t => Citizens(t).Contains(holder)).Select(t => t.Name).ToList();
                text.AppendLine($"  {holder.Name}{(holder.LoggedIn ? " (online)" : "")}, {(home.Count == 0 ? "no town" : string.Join(", ", home))}");
            }
            return ($"Towns and {name}", text.ToString());
        }

        static IEnumerable<Settlement> Towns() => Registrars.Get<Settlement>().All().Where(s => s.Founded);

        static IEnumerable<User> Citizens(Settlement town) => Enumerable.ToList((IEnumerable<User>?)town.Citizens ?? Array.Empty<User>());

        static IEnumerable<Skill> Specialties(User u) => u.Skillset.Skills.Where(s => s.IsSpecialty && !s.IsRoot && s.Level > 0);

        static Vector3 Pos(Settlement town) => new Vector3(town.Position.X, town.Position.Y, town.Position.Z);

        static string NearTown(Vector3 at, List<Settlement> towns)
        {
            var near = towns.OrderBy(t => World.WrappedDistance(at, Pos(t))).FirstOrDefault();
            return near == null ? "" : $", nearest town {near.Name}";
        }

        static Skill? SpecialtyNamed(string text)
        {
            var all = Item.AllItemsExceptHidden.OfType<Skill>().Where(s => s.IsSpecialty && !s.IsRoot).ToList();
            bool Like(Skill s, Func<string, string, bool> test) =>
                test(s.DisplayName.NotTranslated.ToLowerInvariant(), text.Trim().ToLowerInvariant()) ||
                test(s.GetType().Name.ToLowerInvariant(), text.Trim().ToLowerInvariant());
            return all.FirstOrDefault(s => Like(s, (a, b) => a == b || a == b + "skill"))
                ?? all.FirstOrDefault(s => Like(s, (a, b) => a.StartsWith(b)));
        }

        static string Trim(string recipe) => recipe.EndsWith(" Recipe") ? recipe[..^7] : recipe;

        static string OrNone(this string s) => s.Length == 0 ? "no specialties yet" : s;

        static void Show(User user, (string Title, string Body) panel) => user.Player?.OpenInfoPanel(panel.Title, panel.Body, "LaborBoard");
    }
}
