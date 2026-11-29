using CabinInTheWoods.Environment;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CabinInTheWoods.Tests
{
    public class PondModelTests
    {
        const string PondAndDeckPrefabPath = "Assets/_Project/Prefabs/Exterior/LagoEDeque.prefab";

        // Unity doesn't draw the back of a triangle (which side is the front comes from the order of its corners),
        // so water facing down is invisible from above. Its lighting comes from the normals, which must agree.
        // (An EditMode test: the model's mesh can only be read outside of play mode.)
        [Test]
        public void ThePondsWater_FacesTheSky()
        {
            var water = Water();
            var mesh = water.GetComponent<MeshFilter>().sharedMesh;
            var corners = mesh.vertices;
            var triangles = mesh.triangles;

            Assert.That(triangles, Is.Not.Empty);
            for (var i = 0; i < triangles.Length; i += 3)
            {
                var a = water.TransformPoint(corners[triangles[i]]);
                var b = water.TransformPoint(corners[triangles[i + 1]]);
                var c = water.TransformPoint(corners[triangles[i + 2]]);
                Assert.That(Vector3.Cross(b - a, c - a).y, Is.GreaterThan(0f), $"triangle {i / 3} of the water faces down");
            }
            foreach (var normal in mesh.normals)
                Assert.That(water.TransformDirection(normal).y, Is.GreaterThan(0.99f), "the water is lit as if it faced down");
        }

        // The water is modeled in Blender at the terrain's water level; the two have to agree, or the shoreline
        // the terrain digs won't be where the water meets it.
        [Test]
        public void ThePondsWater_SitsAtTheTerrainsWaterLevel()
        {
            var water = Water().GetComponent<Renderer>().bounds;

            Assert.That(water.min.y, Is.EqualTo(ClearingTerrain.PondWaterLevel).Within(0.005f));
            Assert.That(water.max.y, Is.EqualTo(ClearingTerrain.PondWaterLevel).Within(0.005f));
        }

        static Transform Water()
        {
            var water = AssetDatabase.LoadAssetAtPath<GameObject>(PondAndDeckPrefabPath).transform.Find("Lago/Modelo/Agua");
            Assert.That(water, Is.Not.Null, "no water in the pond");
            return water;
        }
    }
}
