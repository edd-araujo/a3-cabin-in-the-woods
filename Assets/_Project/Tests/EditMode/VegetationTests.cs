using System.Collections.Generic;
using System.Linq;
using CabinInTheWoods.Environment;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CabinInTheWoods.Tests
{
    public class VegetationTests
    {
        const string VegetationPrefabPath = "Assets/_Project/Prefabs/Exterior/Vegetacao.prefab";

        static GameObject Vegetation => AssetDatabase.LoadAssetAtPath<GameObject>(VegetationPrefabPath);

        static IEnumerable<Transform> Group(string name)
        {
            var group = Vegetation.transform.Find(name);
            Assert.That(group, Is.Not.Null, $"no {name} in the vegetation");
            return group.Cast<Transform>();
        }

        // Where Unity keeps its built-in primitives (cube, cylinder, sphere, capsule), the gray-box shapes.
        const string BuiltInMeshes = "Library/unity default resources";

        [TestCase("Pinheiros", TestName = "EveryPine_IsBuiltFromAModel_WithNoGrayBoxesLeft")]
        [TestCase("Pedras", TestName = "EveryRock_IsBuiltFromAModel_WithNoGrayBoxesLeft")]
        public void EveryPiece_IsBuiltFromAModel_WithNoGrayBoxesLeft(string group)
        {
            foreach (var piece in Group(group))
            {
                var meshFilters = piece.GetComponentsInChildren<MeshFilter>(true);
                Assert.That(meshFilters, Is.Not.Empty, $"{piece.name} has no mesh");
                foreach (var meshFilter in meshFilters)
                    Assert.That(AssetDatabase.GetAssetPath(meshFilter.sharedMesh), Is.Not.EqualTo(BuiltInMeshes),
                        $"{piece.name} is still a gray box ({meshFilter.name})");
            }
        }

        // The invisible walls around the clearing stand on this circle (see the Terreno prefab).
        const float BoundaryRadius = 17.5f;
        const float MinimumShowing = 0.15f;

        [Test]
        public void EveryRock_IsInsideTheClearing()
        {
            foreach (var rock in Group("Pedras"))
            {
                var spot = new Vector2(rock.position.x, rock.position.z);
                Assert.That(spot.magnitude, Is.LessThan(BoundaryRadius), $"{rock.name} is outside the clearing");
            }
        }

        // Rests on the ground: all around it, its lowest point is under the ground (no gap shows beneath it),
        // and its top still shows above the highest ground it covers.
        [Test]
        public void EveryRock_RestsOnTheGround_NeitherFloatingNorBuried()
        {
            foreach (var rock in Group("Pedras"))
            {
                var vertices = WorldVertices(rock);
                var lowest = vertices.Min(v => v.y);
                var highest = vertices.Max(v => v.y);
                var groundUnder = vertices.Select(v => ClearingTerrain.HeightAt(v.x, v.z)).ToList();

                Assert.That(lowest, Is.LessThan(groundUnder.Min()), $"{rock.name} floats above the ground");
                Assert.That(highest - groundUnder.Max(), Is.GreaterThan(MinimumShowing), $"{rock.name} is buried");
            }
        }

        // How far up from its lowest point a pine's trunk counts as its foot.
        const float TrunkFoot = 0.3f;

        // Stands on the ground: all around the foot of its trunk, the trunk goes into the ground,
        // so no gap shows beneath it, even on a slope.
        [Test]
        public void EveryPine_StandsOnTheGround_WithNoGapUnderItsTrunk()
        {
            foreach (var pine in Group("Pinheiros"))
            {
                var vertices = WorldVertices(pine);
                var lowest = vertices.Min(v => v.y);
                var foot = vertices.Where(v => v.y < lowest + TrunkFoot);
                var groundUnder = foot.Min(v => ClearingTerrain.HeightAt(v.x, v.z));

                Assert.That(lowest, Is.LessThan(groundUnder), $"{pine.name} floats above the ground");
            }
        }

        static List<Vector3> WorldVertices(Transform piece) =>
            piece.GetComponentsInChildren<MeshFilter>(true)
                .SelectMany(meshFilter => meshFilter.sharedMesh.vertices
                    .Select(vertex => meshFilter.transform.TransformPoint(vertex)))
                .ToList();

        // The terrain is a 120 m square centered on the cabin (see ClearingTerrainBuilder): the end of the map.
        const float MapHalfSize = 60f;
        // Only the solid middle of a canopy counts: this share of its half-width, so gaps between skirts show up.
        const float SolidCanopy = 0.5f;
        // The ring of forest right around the clearing ends here; the rest of the forest reaches the map's edge.
        const float EdgeRingOuterRadius = 30f;
        const float ForestOuterRadius = 55f;
        // Where the player stands to look out: just inside the walls, every 10 degrees around the clearing,
        // turning up to 60 degrees to each side, in 3-degree steps.
        const float InsideTheWalls = 0.5f;
        const int StandingStep = 10;
        const int LookingAside = 60;
        const int LookingStep = 3;

        [Test]
        public void TheRingAroundTheClearing_IsDenserThanTheForestBeyondIt()
        {
            var spots = Group("Pinheiros").Select(tree => new Vector2(tree.position.x, tree.position.z)).ToList();

            float Density(float from, float to) =>
                spots.Count(s => s.magnitude >= from && s.magnitude < to) / (Mathf.PI * (to * to - from * from));

            Assert.That(Density(BoundaryRadius, EdgeRingOuterRadius),
                Is.GreaterThan(Density(EdgeRingOuterRadius, ForestOuterRadius)), "trees per square meter");
        }

        // Standing at the invisible wall and looking out, every way the player looks meets a tree
        // before the end of the map.
        [Test]
        public void FromTheEdgeOfTheClearing_EveryViewOutMeetsATreeBeforeTheEndOfTheMap()
        {
            var canopies = Group("Pinheiros").Select(tree =>
            {
                var model = tree.GetComponentInChildren<MeshFilter>(true);
                var extents = model.sharedMesh.bounds.extents;
                var halfWidth = Mathf.Min(extents.x, extents.z) * model.transform.lossyScale.x;
                return (center: new Vector2(tree.position.x, tree.position.z), radius: halfWidth * SolidCanopy);
            }).ToList();

            var openViews = new List<string>();
            for (var standing = 0; standing < 360; standing += StandingStep)
            {
                var spot = Direction(standing) * (BoundaryRadius - InsideTheWalls);
                for (var turn = -LookingAside; turn <= LookingAside; turn += LookingStep)
                {
                    var view = Direction(standing + turn);
                    var toTheEnd = DistanceToTheEndOfTheMap(spot, view);
                    if (!canopies.Any(c => Meets(spot, view, toTheEnd, c.center, c.radius)))
                        openViews.Add($"at {standing}° looking {turn:+0;-0;0}°");
                }
            }

            Assert.That(openViews, Is.Empty, "views reaching the end of the map");
        }

        static Vector2 Direction(float degrees) =>
            new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

        static float DistanceToTheEndOfTheMap(Vector2 from, Vector2 direction)
        {
            float Along(float position, float step) =>
                step > 0f ? (MapHalfSize - position) / step : step < 0f ? (-MapHalfSize - position) / step : float.MaxValue;
            return Mathf.Min(Along(from.x, direction.x), Along(from.y, direction.y));
        }

        static bool Meets(Vector2 from, Vector2 direction, float distance, Vector2 center, float radius)
        {
            var toCenter = center - from;
            var along = Vector2.Dot(toCenter, direction);
            if (along < 0f || along > distance) return false;
            var across = Mathf.Abs(toCenter.x * direction.y - toCenter.y * direction.x);
            return across < radius;
        }

        [TestCase("Pinheiros", TestName = "TheForest_HasAtLeastTwoKindsOfPine")]
        [TestCase("Pedras", TestName = "TheClearing_HasAtLeastTwoKindsOfRock")]
        public void TheGroup_HasAtLeastTwoKinds(string group)
        {
            var kinds = Group(group)
                .Select(piece => piece.GetComponentInChildren<MeshFilter>(true)?.sharedMesh)
                .Where(mesh => mesh != null)
                .Distinct()
                .Count();

            Assert.That(kinds, Is.GreaterThanOrEqualTo(2), $"different models in {group}");
        }
    }
}
