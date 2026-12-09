namespace EcoNil
{
    using System.Collections.Generic;
    using Eco.Gameplay.Objects;
    using Eco.Shared.Math;
    using Eco.Shared.Serialization;
    using Eco.Simulation.Time;
    using Eco.Simulation.WorldLayers;
    using Eco.Simulation.WorldLayers.Layers;

    // Built from DirectCarbonCapture's CarbonCaptureComponent, pointed at the salt layers instead of air pollution.
    // Pumps read SaltWaterSpread (salt at >= 0.3), and that spread is recomputed from the static SaltWater base,
    // so both are lowered: the base so the spread stays down, the spread so the change shows before the next spread tick.
    [Serialized]
    public class SaltClearComponent : WorldObjectComponent
    {
        private int radius;
        private float stepPerInterval;
        private double lastClear = 0;
        private readonly double intervalSeconds = 600;

        public void Initialize(int radius, float stepPerInterval)
        {
            this.radius = radius;
            this.stepPerInterval = stepPerInterval;
        }

        public override void Tick()
        {
            base.Tick();
            if (!this.Enabled || WorldTime.Seconds <= this.lastClear + this.intervalSeconds)
            {
                return;
            }

            this.Lower(LayerNames.SaltWater);
            this.Lower(LayerNames.SaltWaterSpread);
            this.lastClear = WorldTime.Seconds;
        }

        private void Lower(string layerName)
        {
            WorldLayer layer = WorldLayerManager.Obj.GetLayer(layerName);
            if (layer == null)
            {
                return;
            }

            bool changed = false;
            foreach (Vector3i pos in this.RelevantPositions())
            {
                float value = layer.EntryWorldPos(pos.XZ);
                if (value <= 0f)
                {
                    continue;
                }

                layer.SetAtWorldPos(pos.XZ, System.Math.Max(0f, value - this.stepPerInterval));
                changed = true;
            }

            if (changed)
            {
                layer.Modify();
            }
        }

        private IEnumerable<Vector3i> RelevantPositions()
        {
            Vector3i center = this.Parent.Position3i;
            for (int x = -this.radius; x <= this.radius; x++)
            {
                for (int z = -this.radius; z <= this.radius; z++)
                {
                    if ((x * x) + (z * z) > this.radius * this.radius)
                    {
                        continue;
                    }

                    WrappedWorldPosition3i p = WrappedWorldPosition3i.Create(center.X + x, 0, center.Z + z);
                    yield return new Vector3i(p.X, p.Y, p.Z);
                }
            }
        }
    }
}
