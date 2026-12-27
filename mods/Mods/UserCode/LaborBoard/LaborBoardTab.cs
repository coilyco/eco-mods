// LaborBoard tab (COI-5822): the /labor list as a tab on the Contract Board, where players already go
// looking for work, because a slash command is hard to find. Synced properties are one value per object,
// not per viewer, so the nearest-first list opens as a panel for whoever presses the button.
namespace Eco.Mods.LaborBoard
{
    using Eco.Core.Controller;
    using Eco.Core.Utils;
    using Eco.Shared.SharedTypes;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Networking;
    using Eco.Shared.Serialization;
    using System.ComponentModel;

    [Serialized, CreateComponentTabLoc("Labor Board", true), HasIcon("ContractBoardItem"), Priority(900)]
    public class LaborBoardComponent : WorldObjectComponent
    {
        public override WorldObjectComponentClientAvailability Availability => WorldObjectComponentClientAvailability.Always;

        [SyncToView, Autogen, Sort(0), UITypeName("GeneralHeader")]
        public string Title => "Labor Board";

        [SyncToView, Autogen, Sort(1)]
        public string About => "Work orders anywhere in the world that still need labour, nearest to you first, with the skill and level each one needs. Orders needing a skill you lack are marked.";

        [Autogen, RPC, Sort(2), UITypeName("BigButton"), Description("List open work orders that still need labour, nearest to you first.")]
        public void ShowWorkOrders(Player player)
        {
            var (title, body) = LaborBoardCommands.LaborText(player.User);
            player.OpenInfoPanel(title, body, "LaborBoard");
        }
    }
}

namespace Eco.Mods.TechTree
{
    using Eco.Gameplay.Objects;
    using Eco.Mods.LaborBoard;

    [RequireComponent(typeof(LaborBoardComponent))]
    public partial class ContractBoardObject {}
}
