namespace TrafficCone
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Occupancy;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Math;
    using Eco.Shared.Serialization;

    // A placeable one-block barricade (COI-4994). No housing value on purpose: it marks a lane, it is not furniture.
    [Serialized]
    public partial class TrafficConeObject : WorldObject, IRepresentsItem
    {
        public virtual Type RepresentedItemType => typeof(TrafficConeItem);
        public override LocString DisplayName => Localizer.DoStr("Traffic Cone");
        public override TableTextureMode TableTexture => TableTextureMode.Metal;

        static TrafficConeObject()
        {
            AddOccupancy<TrafficConeObject>(
                new List<BlockOccupancy>() { new(new Vector3i(0, 0, 0)) }
            );
        }
    }
}
