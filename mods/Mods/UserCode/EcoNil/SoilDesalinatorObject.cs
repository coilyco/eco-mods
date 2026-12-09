namespace EcoNil
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Components.Auth;
    using Eco.Gameplay.Components.Storage;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Skills;
    using Eco.Mods.TechTree;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Math;
    using Eco.Shared.Serialization;

    // Vanilla 14.3 already has a DesalinatorObject (a pipe filter, salt water item to water item), so this one,
    // which clears the salt layer from land and water around it, takes a distinct type name.
    [Serialized]
    [Tag("Usable")]
    [RequireComponent(typeof(SaltClearComponent))]
    [RequireComponent(typeof(OnOffComponent))]
    [RequireComponent(typeof(PropertyAuthComponent))]
    [RequireComponent(typeof(MinimapComponent))]
    [RequireComponent(typeof(OccupancyRequirementComponent))]
    [RequireComponent(typeof(PowerConsumptionComponent))]
    [RequireComponent(typeof(PowerGridComponent))]
    [RequireComponent(typeof(FuelConsumptionComponent))]
    [RequireComponent(typeof(FuelSupplyComponent))]
    [RepairRequiresSkill(typeof(MechanicsSkill), 1)]
    [RepairRequiresSkill(typeof(SelfImprovementSkill), 5)]
    public partial class SoilDesalinatorObject : WorldObject, IRepresentsItem
    {
        public override TableTextureMode TableTexture => TableTextureMode.Metal;
        public override LocString DisplayName => Localizer.DoStr("Soil Desalinator");
        public virtual Type RepresentedItemType => typeof(SoilDesalinatorItem);
        private static readonly string[] fuelTagList = new[] { "Salt Filter" }; //noloc

        // Balancing Configuration

        public static readonly int radius = 20;
        public static readonly float saltStepPerInterval = 0.25f;
        public static readonly int powerConsumption = 1000;
        public static readonly int joulesPerSecond = 25;

        static SoilDesalinatorObject()
        {
            AddOccupancy<SoilDesalinatorObject>(
                new List<BlockOccupancy>() { new(new Vector3i(0, 0, 0)) }
            );
        }

        protected override void Initialize()
        {
            this.GetComponent<FuelSupplyComponent>().Initialize(2, fuelTagList);
            this.GetComponent<FuelConsumptionComponent>().Initialize(joulesPerSecond);
            this.GetComponent<MinimapComponent>().SetCategory(Localizer.DoStr("Power"));
            this.GetComponent<PowerConsumptionComponent>().Initialize(powerConsumption);
            this.GetComponent<PowerGridComponent>().Initialize(10, new ElectricPower());
            this.GetComponent<SaltClearComponent>().Initialize(radius, saltStepPerInterval);
        }

        public override void Tick()
        {
            base.Tick();
            this.SetAnimatedState("Operating", this.Operating);
        }
    }
}
