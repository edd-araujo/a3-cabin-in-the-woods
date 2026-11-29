using CabinInTheWoods.Environment;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CabinInTheWoods.Tests
{
    public class PondModelTests
    {
        const string PondAndDeckPrefabPath = "Assets/_Project/Prefabs/Exterior/LagoEDeque.prefab";

        // Unity doesn't draw the back of a face, so water facing down is invisible from above.
        // (An EditMode test: the model's mesh can only be read outside of play mode.)
        [Test]
        public void ThePondsWater_FacesTheSky()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PondAndDeckPrefabPath);
            var water = prefab.transform.Find("Lago/Modelo/Agua");
            var mesh = water.GetComponent<MeshFilter>().sharedMesh;

            Assert.That(mesh.normals, Is.Not.Empty);
            foreach (var normal in mesh.normals)
                Assert.That(water.TransformDirection(normal).y, Is.GreaterThan(0.99f), "part of the water faces down");
        }

        // The water is modeled in Blender at the terrain's water level; the two have to agree, or the shoreline
        // the terrain digs won't be where the water meets it.
        [Test]
        public void ThePondsWater_SitsAtTheTerrainsWaterLevel()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PondAndDeckPrefabPath);
            var water = prefab.transform.Find("Lago/Modelo/Agua").GetComponent<Renderer>().bounds;

            Assert.That(water.min.y, Is.EqualTo(ClearingTerrain.PondWaterLevel).Within(0.005f));
            Assert.That(water.max.y, Is.EqualTo(ClearingTerrain.PondWaterLevel).Within(0.005f));
        }
    }
}
