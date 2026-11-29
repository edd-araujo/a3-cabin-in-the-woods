using CabinInTheWoods.Environment;
using NUnit.Framework;
using UnityEngine;

namespace CabinInTheWoods.Tests
{
    public class ClearingTerrainTests
    {
        [Test]
        public void TheGroundUnderTheCabinAndTheWoodpile_IsFlatAtZero()
        {
            // Cabin base (6.1 x 5.1 m at the origin), front step and the woodpile on the right.
            for (var x = -3.05f; x <= 6.0f; x += 0.25f)
            for (var z = -3.2f; z <= 2.55f; z += 0.25f)
                Assert.That(ClearingTerrain.HeightAt(x, z), Is.EqualTo(0f).Within(0.01f), $"at ({x}, {z})");
        }

        [Test]
        public void TheOpenClearing_HasSmallHeightVariations()
        {
            var lowest = float.MaxValue;
            var highest = float.MinValue;
            for (var x = -13f; x <= 13f; x += 0.5f)
            for (var z = -13f; z <= 13f; z += 0.5f)
            {
                // The pond's basin has its own, deliberate depth: only the bumps count here.
                if (x * x + z * z > 13f * 13f || IsInThePondsBasin(x, z)) continue;
                var height = ClearingTerrain.HeightAt(x, z);
                lowest = Mathf.Min(lowest, height);
                highest = Mathf.Max(highest, height);
            }

            Assert.That(highest - lowest, Is.InRange(0.15f, 1f));
        }

        [Test]
        public void TheGround_RisesInEveryDirectionBeyondTheClearing()
        {
            for (var degrees = 0; degrees < 360; degrees += 10)
            {
                var direction = Quaternion.Euler(0f, degrees, 0f) * Vector3.forward;
                var inside = ClearingTerrain.HeightAt(direction.x * 10f, direction.z * 10f);
                var outside = ClearingTerrain.HeightAt(direction.x * 30f, direction.z * 30f);

                Assert.That(outside - inside, Is.GreaterThan(1f), $"toward {degrees} degrees");
            }
        }

        [Test]
        public void InsideTheBoundary_NoSlopeOutOfTheWaterIsSteeperThanAGentleHill()
        {
            const float step = 0.25f;
            var maxSlope = Mathf.Tan(20f * Mathf.Deg2Rad);
            var neighbors = new[] { new Vector2(step, 0f), new Vector2(0f, step), new Vector2(step, step), new Vector2(step, -step) };
            for (var x = -17.5f; x <= 17.5f; x += step)
            for (var z = -17.5f; z <= 17.5f; z += step)
            {
                if (x * x + z * z > 17.5f * 17.5f) continue;
                var here = ClearingTerrain.HeightAt(x, z);

                // A step is walkable unless both ends are under the water, so the waterline counts too.
                foreach (var offset in neighbors)
                {
                    var next = ClearingTerrain.HeightAt(x + offset.x, z + offset.y);
                    if (!IsUnderTheWater(here) || !IsUnderTheWater(next))
                        Assert.That(Mathf.Abs(next - here), Is.LessThan(maxSlope * offset.magnitude), $"at ({x}, {z})");
                }
            }
        }

        static bool IsUnderTheWater(float height) => height < ClearingTerrain.PondWaterLevel;

        // The pond with its banks: a 14 x 12 m oval around its center, a little wider than the dug ground.
        static bool IsInThePondsBasin(float x, float z) =>
            Mathf.Pow((x + 8f) / 7f, 2f) + Mathf.Pow((z + 9f) / 6f, 2f) < 1f;

        // The pond sits at the front left of the clearing, centered near (-8, -9).
        [Test]
        public void ThePond_IsABasinWellBelowTheWater()
        {
            Assert.That(ClearingTerrain.HeightAt(-8f, -9f), Is.LessThan(ClearingTerrain.PondWaterLevel - 0.5f));
        }

        // About 12 x 10 m around the pond's center: its banks, off the trail.
        static Vector2 AroundThePond(int degrees) =>
            new(-8f + 6.2f * Mathf.Cos(degrees * Mathf.Deg2Rad), -9f + 5.2f * Mathf.Sin(degrees * Mathf.Deg2Rad));

        [Test]
        public void AllAroundThePond_TheGroundRisesAboveTheWater()
        {
            for (var degrees = 0; degrees < 360; degrees += 10)
            {
                var point = AroundThePond(degrees);
                Assert.That(ClearingTerrain.HeightAt(point.x, point.y), Is.GreaterThan(ClearingTerrain.PondWaterLevel + 0.15f),
                    $"at {point}");
            }
        }

        [Test]
        public void AllAroundThePond_TheShoreIsMud()
        {
            for (var degrees = 0; degrees < 360; degrees += 10)
            {
                // Walking in from the bank toward the center, until the water's edge.
                var from = AroundThePond(degrees);
                var center = new Vector2(-8f, -9f);
                var shore = from;
                var reachedTheWater = false;
                for (var step = 0; step <= 100 && !reachedTheWater; step++)
                {
                    shore = Vector2.Lerp(from, center, step / 100f);
                    reachedTheWater = ClearingTerrain.HeightAt(shore.x, shore.y) <= ClearingTerrain.PondWaterLevel;
                }

                Assert.That(reachedTheWater, Is.True, $"from {from}, never reached the water");
                Assert.That(ClearingTerrain.DirtAt(shore.x, shore.y), Is.GreaterThan(0.9f), $"at {shore}");
            }
        }

        // Centers of the gray-box trail pieces, from the door step out to the front of the clearing.
        static readonly Vector2[] TrailPoints =
        {
            new(-0.05f, -2.95f), new(-0.51f, -5.45f), new(-0.70f, -7.95f),
            new(-0.51f, -10.45f), new(0.26f, -14.45f),
        };

        [Test]
        public void TheTrail_IsDirtFromTheDoorStepToTheFrontOfTheClearing()
        {
            foreach (var point in TrailPoints)
                Assert.That(ClearingTerrain.DirtAt(point.x, point.y), Is.GreaterThan(0.9f), $"at {point}");
        }

        [Test]
        public void TheTrail_ReachesTheBoundary()
        {
            var dirtiest = 0f;
            for (var x = -2f; x <= 2f; x += 0.1f)
                dirtiest = Mathf.Max(dirtiest, ClearingTerrain.DirtAt(x, -17.5f));

            Assert.That(dirtiest, Is.GreaterThan(0.9f));
        }

        [Test]
        public void AwayFromTheTrailAndTheYard_TheGroundIsGrass()
        {
            Vector2[] grass =
            {
                new(-2.7f, -7.95f), new(1.3f, -7.95f), new(6f, -10f), new(10f, 0f), new(-6f, 6f), new(0f, 10f),
            };
            foreach (var point in grass)
                Assert.That(ClearingTerrain.DirtAt(point.x, point.y), Is.LessThan(0.1f), $"at {point}");
        }

        [Test]
        public void TheTrailInsideTheClearing_IsLevelWithTheCabin_SoThePlayerSpawnsOnTheGround()
        {
            // The player starts on the trail at (0, 0.05, -13.5).
            Assert.That(ClearingTerrain.HeightAt(0f, -13.5f), Is.EqualTo(0f).Within(0.02f));
            foreach (var point in TrailPoints)
                Assert.That(ClearingTerrain.HeightAt(point.x, point.y), Is.EqualTo(0f).Within(0.02f), $"at {point}");
        }
    }
}
