namespace MinesQuarries
{
    using System;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Skills;
    using Eco.Mods.TechTree;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Math;
    using Eco.Shared.Serialization;
    using Eco.Shared.SharedTypes;

    [Serialized]
    [RequireComponent(typeof(OnOffComponent))]
    [RequireComponent(typeof(PropertyAuthComponent))]
    [RequireComponent(typeof(PublicStorageComponent))]
    [RequireComponent(typeof(PluginModulesComponent))]
    [RequireComponent(typeof(OccupancyRequirementComponent))]
    [RequireComponent(typeof(CraftingComponent))]
    [RequireComponent(typeof(MinimapComponent))]
    [RequireComponent(typeof(LinkComponent))]
    [RequireComponent(typeof(PartsComponent))]
    [RepairRequiresSkill(typeof(MechanicsSkill), 1)]
    [Tag("Usable")]
    public partial class MineObject : WorldObject
    {
        public override TableTextureMode TableTexture => TableTextureMode.Metal;
        public override InteractionTargetPriority TargetPriority => InteractionTargetPriority.High;

        protected override void Initialize()
        {
            MinimapComponent minimap = this.GetComponent<MinimapComponent>();
            minimap.SetCategory(Localizer.DoStr("Crafting"));

            PublicStorageComponent storage = this.GetComponent<PublicStorageComponent>();
            storage.Initialize(25);
            storage.Storage.AddInvRestriction(new NoBuildingRestriction());
            storage.Storage.AddInvRestriction(new ExcavatableRestriction());

            this.GetComponent<PartsComponent>()
                .Config(
                    () => LocString.Empty,
                    new PartsComponent.PartInfo[]
                    {
                        new() { TypeName = nameof(GearboxItem), Quantity = 2 },
                    }
                );
        }
    }

    [Serialized]
    [RequireComponent(typeof(IronMineComponent))]
    public partial class IronMineObject : MineObject, IRepresentsItem
    {
        public virtual Type RepresentedItemType => typeof(IronMineItem);
        public override LocString DisplayName => Localizer.DoStr("Iron Mine");
    }

    [Serialized]
    [AllowPluginModules(
        ItemTypes = new[] { typeof(MiningAdvancedUpgradeItem), typeof(AdvancedUpgradeItem) }
    )]
    [LocDisplayName("Iron Mine")]
    [LocDescription(
        "For the extraction of iron ore. Must be placed above an iron deposit. Produces waste rock and pollution. Doesn't exhaust the deposit."
    )]
    [Eco.Gameplay.Items.SalvageCost(typeof(Eco.Mods.TechTree.WoodScrap), 2.2f, typeof(Eco.Mods.TechTree.IronScrap), 12f, typeof(Eco.Mods.TechTree.BioResidue), 1.4f, typeof(Eco.Mods.TechTree.CopperScrap), 4f)]
    public partial class IronMineItem : WorldObjectItem<IronMineObject>
    {
        protected override OccupancyContext GetOccupancyContext =>
            new SideAttachedContext(
                0 | DirectionAxisFlags.Down,
                WorldObject.GetOccupancyInfo(this.WorldObjectType)
            );
    }

    [Serialized]
    [RequireComponent(typeof(CopperMineComponent))]
    public partial class CopperMineObject : MineObject, IRepresentsItem
    {
        public virtual Type RepresentedItemType => typeof(CopperMineItem);
        public override LocString DisplayName => Localizer.DoStr("Copper Mine");
    }

    [Serialized]
    [AllowPluginModules(
        ItemTypes = new[] { typeof(MiningAdvancedUpgradeItem), typeof(AdvancedUpgradeItem) }
    )]
    [LocDisplayName("Copper Mine")]
    [LocDescription(
        "For the extraction of copper ore. Must be placed above a copper deposit. Produces waste rock and pollution. Doesn't exhaust the deposit."
    )]
    [Eco.Gameplay.Items.SalvageCost(typeof(Eco.Mods.TechTree.WoodScrap), 2.2f, typeof(Eco.Mods.TechTree.IronScrap), 12f, typeof(Eco.Mods.TechTree.BioResidue), 1.4f, typeof(Eco.Mods.TechTree.CopperScrap), 4f)]
    public partial class CopperMineItem : WorldObjectItem<CopperMineObject>
    {
        protected override OccupancyContext GetOccupancyContext =>
            new SideAttachedContext(
                0 | DirectionAxisFlags.Down,
                WorldObject.GetOccupancyInfo(this.WorldObjectType)
            );
    }

    [Serialized]
    [RequireComponent(typeof(GoldMineComponent))]
    public partial class GoldMineObject : MineObject, IRepresentsItem
    {
        public virtual Type RepresentedItemType => typeof(GoldMineItem);
        public override LocString DisplayName => Localizer.DoStr("Gold Mine");
    }

    [Serialized]
    [AllowPluginModules(
        ItemTypes = new[] { typeof(MiningAdvancedUpgradeItem), typeof(AdvancedUpgradeItem) }
    )]
    [LocDisplayName("Gold Mine")]
    [LocDescription(
        "For the extraction of gold ore. Must be placed above a gold deposit. Produces waste rock and pollution. Doesn't exhaust the deposit."
    )]
    [Eco.Gameplay.Items.SalvageCost(typeof(Eco.Mods.TechTree.WoodScrap), 2.2f, typeof(Eco.Mods.TechTree.IronScrap), 12f, typeof(Eco.Mods.TechTree.BioResidue), 1.4f, typeof(Eco.Mods.TechTree.CopperScrap), 4f)]
    public partial class GoldMineItem : WorldObjectItem<GoldMineObject>
    {
        protected override OccupancyContext GetOccupancyContext =>
            new SideAttachedContext(
                0 | DirectionAxisFlags.Down,
                WorldObject.GetOccupancyInfo(this.WorldObjectType)
            );
    }

    [Serialized]
    [RequireComponent(typeof(CoalMineComponent))]
    public partial class CoalMineObject : MineObject, IRepresentsItem
    {
        public virtual Type RepresentedItemType => typeof(CoalMineItem);
        public override LocString DisplayName => Localizer.DoStr("Coal Mine");
    }

    [Serialized]
    [AllowPluginModules(
        ItemTypes = new[] { typeof(MiningAdvancedUpgradeItem), typeof(AdvancedUpgradeItem) }
    )]
    [LocDisplayName("Coal Mine")]
    [LocDescription(
        "For the extraction of coal. Must be placed above a coal deposit. Produces waste rock and pollution. Doesn't exhaust the deposit."
    )]
    [Eco.Gameplay.Items.SalvageCost(typeof(Eco.Mods.TechTree.WoodScrap), 2.2f, typeof(Eco.Mods.TechTree.IronScrap), 12f, typeof(Eco.Mods.TechTree.BioResidue), 1.4f, typeof(Eco.Mods.TechTree.CopperScrap), 4f)]
    public partial class CoalMineItem : WorldObjectItem<CoalMineObject>
    {
        protected override OccupancyContext GetOccupancyContext =>
            new SideAttachedContext(
                0 | DirectionAxisFlags.Down,
                WorldObject.GetOccupancyInfo(this.WorldObjectType)
            );
    }

    [Serialized]
    [RequireComponent(typeof(SulfurMineComponent))]
    public partial class SulfurMineObject : MineObject, IRepresentsItem
    {
        public virtual Type RepresentedItemType => typeof(SulfurMineItem);
        public override LocString DisplayName => Localizer.DoStr("Sulfur Mine");
    }

    [Serialized]
    [AllowPluginModules(
        ItemTypes = new[] { typeof(MiningAdvancedUpgradeItem), typeof(AdvancedUpgradeItem) }
    )]
    [LocDisplayName("Sulfure Mine")]
    [LocDescription(
        "For the extraction of sulfur. Must be placed above a sulfur deposit. Produces waste rock and pollution. Doesn't exhaust the deposit."
    )]
    [Eco.Gameplay.Items.SalvageCost(typeof(Eco.Mods.TechTree.WoodScrap), 2.2f, typeof(Eco.Mods.TechTree.IronScrap), 12f, typeof(Eco.Mods.TechTree.BioResidue), 1.4f, typeof(Eco.Mods.TechTree.CopperScrap), 4f)]
    public partial class SulfurMineItem : WorldObjectItem<SulfurMineObject>
    {
        protected override OccupancyContext GetOccupancyContext =>
            new SideAttachedContext(
                0 | DirectionAxisFlags.Down,
                WorldObject.GetOccupancyInfo(this.WorldObjectType)
            );
    }
}
