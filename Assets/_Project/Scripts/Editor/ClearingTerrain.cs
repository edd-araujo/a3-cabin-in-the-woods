using UnityEngine;

namespace CabinInTheWoods.Environment
{
    /// <summary>
    /// Shape of the clearing's ground, in world meters (cabin at the origin, front door facing -Z).
    /// </summary>
    public static class ClearingTerrain
    {
        /// <summary>Height (y) of the pond's water surface.</summary>
        public const float PondWaterLevel = -0.25f;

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
        const float PadBlend = 3.5f;

        // Pond at the front left: a basin whose shoreline is a wobbly ellipse. The ground slopes from the clearing's
        // level down past the water to the bed, gently enough above the water to walk down to the shore.
        static readonly Vector2 PondCenter = new(-8f, -9f);
        static readonly Vector2 PondRadii = new(4.4f, 3.5f);
        const float PondBedHeight = -0.9f;
        const float PondBankWidth = 1.5f;   // from the clearing's level down to the water
        const float PondShelfWidth = 2.7f;  // from the water down to the bed
        // A strip of mud along the shore, and under the water.
        const float ShoreMudWidth = 0.3f;
        const float ShoreMudSoftness = 0.4f;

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
            return (bumps + EdgeRise(x, z)) * (1f - flat) + PondDip(x, z);
        }

        /// <summary>How much of the ground is dirt (1) instead of grass (0) at a world position.</summary>
        public static float DirtAt(float x, float z) =>
            Mathf.Max(TrailDirt(x, z), YardDirt(x, z), ShoreMud(x, z));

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

        static float ShoreMud(float x, float z) =>
            Falloff((DistanceFromShore(x, z) - ShoreMudWidth) / ShoreMudSoftness);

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
            var outsideThePond = Mathf.Max(DistanceFromShore(x, z) - PondBankWidth, 0f);
            var distance = Mathf.Min(DistanceOutside(CabinPad, x, z), outsideThePond);
            return Falloff(distance / PadBlend);
        }

        /// <summary>The pond basin's change to the ground's height at a world position: negative in it, 0 away from it.</summary>
        static float PondDip(float x, float z)
        {
            var acrossTheSlope = (DistanceFromShore(x, z) + PondShelfWidth) / (PondShelfWidth + PondBankWidth);
            return PondBedHeight * Falloff(acrossTheSlope);
        }

        /// <summary>Roughly how far a world position is outside the pond's shoreline, in meters (negative inside).</summary>
        static float DistanceFromShore(float x, float z)
        {
            var offset = new Vector2(x, z) - PondCenter;
            var angle = Mathf.Atan2(offset.y, offset.x);
            // Two gentle bulges and dents so the shoreline isn't a perfect ellipse.
            var wobble = 1f + 0.08f * Mathf.Sin(2f * angle + 0.7f) + 0.06f * Mathf.Sin(3f * angle + 2.1f);
            var shoreRadii = new Vector2(offset.x / PondRadii.x, offset.y / PondRadii.y).magnitude / wobble;
            var shoreRadius = offset.sqrMagnitude > 0f ? offset.magnitude / shoreRadii : PondRadii.y;
            return (shoreRadii - 1f) * shoreRadius;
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
