using UnityEngine;

namespace CabinInTheWoods.Environment
{
    /// <summary>
    /// Shape of the clearing's ground, in world meters (cabin at the origin, front door facing -Z).
    /// </summary>
    public static class ClearingTerrain
    {
        // Gentle bumps across the clearing.
        const float BumpHeight = 0.3f;
        const float BumpSize = 9f;

        // Beyond the clearing the ground climbs into low hills, hiding where the map ends.
        const float EdgeStart = 14f;
        const float EdgeEnd = 35f;
        const float EdgeHeight = 4f;
        const float HillHeight = 0.8f;
        const float HillSize = 7f;
        const float HillRampWidth = 10f;

        // Flat pad under the cabin, its front step, the chimney and the woodpile on the right.
        static readonly Rect CabinPad = Rect.MinMaxRect(-3.8f, -3.9f, 6.5f, 3.3f);
        // Flat ground under the placeholder pond and its dock, at the front left.
        static readonly Rect PondPad = Rect.MinMaxRect(-13.3f, -13.3f, -2.7f, -4.7f);
        const float PadBlend = 3.5f;

        // Dirt trail from the door step out through the front of the clearing, winding gently (same curve as the
        // Blender blockout). It fades out among the trees.
        const float TrailStartZ = -2.6f;
        const float TrailSwing = 0.7f;
        const float TrailBendsPerMeter = 0.3f;
        const float TrailBendOffsetZ = 2.7f;
        const float TrailFadeStartZ = -26f;
        const float TrailFadeEndZ = -30f;
        const float TrailHalfWidth = 0.7f;
        const float TrailEdgeSoftness = 0.3f;
        const float TrailWobble = 0.12f;
        // The bumps level out across this width around the trail, so the walk to the door is smooth.
        const float TrailLevelHalfWidth = 1.2f;
        const float TrailLevelBlend = 2f;

        // Bare dirt yard around the cabin.
        static readonly Vector2 YardCenter = new(0.3f, -0.6f);
        static readonly Vector2 YardRadii = new(5.3f, 4.6f);
        const float YardEdgeSoftness = 1.2f;

        /// <summary>Ground height (y) at a world position.</summary>
        public static float HeightAt(float x, float z)
        {
            var flat = FlatPadWeight(x, z);
            var bumps = Bumps(x, z) * (1f - TrailLevelWeight(x, z));
            return (bumps + EdgeRise(x, z)) * (1f - flat);
        }

        /// <summary>How much of the ground is dirt (1) instead of grass (0) at a world position.</summary>
        public static float DirtAt(float x, float z) => Mathf.Max(TrailDirt(x, z), YardDirt(x, z));

        static float TrailX(float z) => TrailSwing * Mathf.Sin((z + TrailBendOffsetZ) * TrailBendsPerMeter);

        static float DistanceToTrail(float x, float z) =>
            z > TrailStartZ
                ? Vector2.Distance(new Vector2(x, z), new Vector2(TrailX(TrailStartZ), TrailStartZ))
                : Mathf.Abs(x - TrailX(z));

        static float TrailLevelWeight(float x, float z) =>
            Falloff((DistanceToTrail(x, z) - TrailLevelHalfWidth) / TrailLevelBlend);

        static float TrailDirt(float x, float z)
        {
            var distance = DistanceToTrail(x, z);
            var halfWidth = TrailHalfWidth + (Mathf.PerlinNoise(z * 0.4f, 7.3f) - 0.5f) * 2f * TrailWobble;
            var across = Falloff((distance - halfWidth) / TrailEdgeSoftness);
            var along = Ramp(TrailFadeEndZ, TrailFadeStartZ, z);
            return across * along;
        }

        static float YardDirt(float x, float z)
        {
            var offset = new Vector2((x - YardCenter.x) / YardRadii.x, (z - YardCenter.y) / YardRadii.y);
            var beyondEdge = (offset.magnitude - 1f) * Mathf.Min(YardRadii.x, YardRadii.y);
            return Falloff(beyondEdge / YardEdgeSoftness + 0.5f);
        }

        static float EdgeRise(float x, float z)
        {
            var distance = Mathf.Sqrt(x * x + z * z);
            var rise = EdgeHeight * Ramp(EdgeStart, EdgeEnd, distance);
            var hills = Mathf.PerlinNoise(x / HillSize + 57.1f, z / HillSize + 4.9f) * HillHeight;
            return rise + hills * Ramp(EdgeStart, EdgeStart + HillRampWidth, distance);
        }

        static float Bumps(float x, float z) =>
            (Mathf.PerlinNoise(x / BumpSize + 31.7f, z / BumpSize + 12.3f) - 0.5f) * 2f * BumpHeight;

        static float FlatPadWeight(float x, float z)
        {
            var distance = Mathf.Min(DistanceOutside(CabinPad, x, z), DistanceOutside(PondPad, x, z));
            return Falloff(distance / PadBlend);
        }

        /// <summary>1 at or below 0, easing smoothly down to 0 at 1 and beyond.</summary>
        static float Falloff(float t) => 1f - Mathf.SmoothStep(0f, 1f, t);

        /// <summary>0 at <paramref name="from"/>, easing smoothly up to 1 at <paramref name="to"/>.</summary>
        static float Ramp(float from, float to, float value) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, value));

        static float DistanceOutside(Rect rect, float x, float z)
        {
            var dx = Mathf.Max(rect.xMin - x, 0f, x - rect.xMax);
            var dz = Mathf.Max(rect.yMin - z, 0f, z - rect.yMax);
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
