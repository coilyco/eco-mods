namespace TrafficCone
{
    using Eco.Core.Controller;
    using Eco.Core.Items;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Gameplay.Systems.NewTooltip;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Math;
    using Eco.Shared.Serialization;

    [Serialized]
    [Weight(500)]
    [LocDisplayName("Traffic Cone")]
    [LocDescription(
        "A moulded plastic cone on a rubber base. Set a row of them down to close a lane or mark off a worksite."
    )]
    [IconGroup("World Object Minimap")]
    public partial class TrafficConeItem : WorldObjectItem<TrafficConeObject>, IPersistentData
    {
        public override LocString DisplayNamePlural => Localizer.DoStr("Traffic Cones");

        protected override OccupancyContext GetOccupancyContext =>
            new SideAttachedContext(
                0 | DirectionAxisFlags.Down,
                WorldObject.GetOccupancyInfo(this.WorldObjectType)
            );

        [
            Serialized,
            SyncToView,
            NewTooltipChildren(CacheAs.Instance, flags: TTFlags.AllowNonControllerTypeForChildren)
        ]
        public object? PersistentData { get; set; }
    }
}
