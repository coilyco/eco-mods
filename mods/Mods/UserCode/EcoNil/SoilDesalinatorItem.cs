namespace EcoNil
{
    using Eco.Core.Controller;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Math;
    using Eco.Shared.Serialization;
    using Eco.Shared.Utils;

    [Serialized]
    [Weight(10000)]
    [LocDisplayName("Soil Desalinator")]
    [LocDescription(
        "Draws salt out of the ground and water around it, so nearby pumps give fresh water and salted farmland can be planted again. Burns a Salt Filter Cartridge while powered."
    )]
    [IconGroup("World Object Minimap")]
    [Eco.Gameplay.Items.SalvageCost(typeof(Eco.Mods.TechTree.BioResidue), 0.2f, typeof(Eco.Mods.TechTree.CopperScrap), 3.8f, typeof(Eco.Mods.TechTree.IronScrap), 14.2f, typeof(Eco.Mods.TechTree.ElectronicScrap), 1f)]
    public partial class SoilDesalinatorItem : WorldObjectItem<SoilDesalinatorObject>, IPersistentData
    {
        protected override OccupancyContext GetOccupancyContext =>
            new SideAttachedContext(
                0 | DirectionAxisFlags.Down,
                WorldObject.GetOccupancyInfo(this.WorldObjectType)
            );

        [NewTooltip(CacheAs.SubType, 7)]
        public static LocString PowerConsumptionTooltip() =>
            Localizer.Do(
                $"Consumes: {Text.Info(SoilDesalinatorObject.powerConsumption)}w of {new ElectricPower().Name} power."
            );

        [
            Serialized,
            SyncToView,
            NewTooltipChildren(CacheAs.Instance, flags: TTFlags.AllowNonControllerTypeForChildren)
        ]
        public object? PersistentData { get; set; }
    }

    [Serialized]
    [Weight(1)]
    [LocDisplayName("Salt Filter Cartridge")]
    [LocDescription("An ion exchange cartridge that binds salt. It is the fuel a Soil Desalinator burns.")]
    [Fuel(1000000)]
    [Tag("Salt Filter")]
    [Eco.Gameplay.Items.SalvageCost(typeof(Eco.Mods.TechTree.PlasticScrap), 4f)]
    public partial class SaltFilterCartridgeItem : Item
    {
        public override LocString DisplayNamePlural => Localizer.DoStr("Salt Filter Cartridges");
    }
}
