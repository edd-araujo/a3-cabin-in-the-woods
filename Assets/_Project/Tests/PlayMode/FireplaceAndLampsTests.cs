using System.Linq;
using CabinInTheWoods.Interaction;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CabinInTheWoods.Tests
{
    public class FireplaceAndLampsTests
    {
        const string FireplaceAndLampsPrefabPath = "Assets/_Project/Prefabs/Interior/LareiraELuminarias.prefab";
        const string CabinPrefabPath = "Assets/_Project/Prefabs/Cabana.prefab";
        const string ModelsFolder = "Assets/_Project/Art/Models/";

        // Away from the origin, where other tests put things. The fireplace, lamps and cabin all share
        // the cabin's space: the front faces -Z, the fireplace stands against the right wall (+X).
        static readonly Vector3 AwayFromOtherTests = new Vector3(0f, 0f, 60f);

        GameObject fireplaceAndLamps;
        GameObject cabin;

        static GameObject CabinPrefab => AssetDatabase.LoadAssetAtPath<GameObject>(CabinPrefabPath);

        static GameObject FireplaceAndLampsPrefab =>
            AssetDatabase.LoadAssetAtPath<GameObject>(FireplaceAndLampsPrefabPath);

        Transform Fireplace => fireplaceAndLamps.transform.Find("Lareira");
        Transform Fire => Fireplace.Find("Fogo");

        [TearDown]
        public void TearDown()
        {
            if (fireplaceAndLamps != null) Object.DestroyImmediate(fireplaceAndLamps);
            if (cabin != null) Object.DestroyImmediate(cabin);
        }

        [Test]
        public void TheFireplaceAndLamps_AreBuiltFromTheModels_WithNoGrayBoxesLeft()
        {
            var meshFilters = FireplaceAndLampsPrefab.GetComponentsInChildren<MeshFilter>(true);

            Assert.That(meshFilters, Is.Not.Empty);
            foreach (var meshFilter in meshFilters)
                Assert.That(AssetDatabase.GetAssetPath(meshFilter.sharedMesh), Does.StartWith(ModelsFolder),
                    $"{meshFilter.name} is still a gray box");
        }

        // From the fire, stone on every side but the room's.
        [Test]
        [TestCase(1f, 0f, 0f, 0.4f, TestName = "TheFire_HasTheBackOfTheFireboxBehindIt")]
        [TestCase(0f, 1f, 0f, 0.8f, TestName = "TheFire_HasTheFireplaceAboveIt")]
        [TestCase(0f, 0f, 1f, 0.6f, TestName = "TheFire_HasASideOfTheFireboxToItsLeft")]
        [TestCase(0f, 0f, -1f, 0.6f, TestName = "TheFire_HasASideOfTheFireboxToItsRight")]
        public void TheFire_BurnsInsideTheFirebox(float x, float y, float z, float within)
        {
            Place();

            var hitSomething = Physics.Raycast(Fire.position, new Vector3(x, y, z), out var hit, within);

            Assert.That(hitSomething, Is.True, "the fire isn't enclosed on that side");
            Assert.That(hit.collider.transform.IsChildOf(Fireplace), Is.True, $"hit {hit.collider.name}, not the fireplace");
        }

        [Test]
        public void TheFirebox_OpensTowardTheRoom()
        {
            Place();

            var blocked = Physics.Raycast(Fire.position, Vector3.left, out var hit, 1.5f);

            Assert.That(blocked, Is.False, $"the fire is walled off from the room by {(blocked ? hit.collider.name : "")}");
        }

        [Test]
        public void TheFiresLightAndSound_ComeFromTheFirebox()
        {
            Place();
            var light = Fire.GetComponentInChildren<Light>(true).transform.position;
            var sound = Fire.GetComponentInChildren<AudioSource>(true).transform.position;

            Assert.That(Vector3.Distance(light, Fire.position), Is.LessThan(0.45f), "the light is far from the fire");
            Assert.That(Physics.CheckSphere(light, 0.05f), Is.False, "the light is buried in the stone");
            Assert.That(Vector3.Distance(sound, Fire.position), Is.LessThan(0.3f), "the sound is far from the fire");
        }

        [Test]
        [TestCase("Luminaria", TestName = "TheHangingLampsLight_ShinesFromItsBulb")]
        [TestCase("Lamparina", TestName = "TheLanternsLight_ShinesFromItsFlame")]
        public void ALampsLight_ShinesFromItsGlowingPart(string lampName)
        {
            Place();
            var lamp = fireplaceAndLamps.transform.Find(lampName);
            var light = lamp.GetComponentInChildren<Light>(true).transform.position;

            var glow = GlowingParts(lamp).Single();

            Assert.That(Mathf.Sqrt(glow.bounds.SqrDistance(light)), Is.LessThan(0.08f),
                $"the light is away from {glow.name}");
        }

        [Test]
        [TestCase("Luminaria", TestName = "TheHangingLampsClick_ComesFromTheLamp")]
        [TestCase("Lamparina", TestName = "TheLanternsClick_ComesFromTheLantern")]
        public void ALampsClick_ComesFromTheLamp(string lampName)
        {
            Place();
            var lamp = fireplaceAndLamps.transform.Find(lampName);
            var glow = GlowingParts(lamp).Single().bounds;

            var click = lamp.GetComponentInChildren<AudioSource>(true).transform.position;

            Assert.That(Mathf.Sqrt(glow.SqrDistance(click)), Is.LessThan(0.3f), "the click comes from somewhere else");
        }

        [Test]
        public void TheInsideChimney_StandsInFrontOfTheOutsideChimney()
        {
            Place();
            PlaceCabin();
            var inside = Chimney(fireplaceAndLamps).bounds;
            var outside = Chimney(cabin).bounds;

            Assert.That(inside.center.z, Is.EqualTo(outside.center.z).Within(0.08f), "the chimneys aren't lined up");
            Assert.That(inside.size.z, Is.EqualTo(outside.size.z).Within(0.15f), "the chimneys aren't the same width");
            var throughTheWall = outside.min.x - inside.max.x;
            Assert.That(throughTheWall, Is.InRange(0f, 0.45f), "there's more than the wall between the chimneys");
        }

        [Test]
        public void TheInsideChimney_ReachesTheRoof()
        {
            Place();
            PlaceCabin();
            var inside = Chimney(fireplaceAndLamps).bounds;
            // Just in front of the chimney, a little below its top.
            var nearTheTop = new Vector3(inside.min.x - 0.05f, inside.max.y - 0.25f, inside.center.z);

            var hitSomething = Physics.Raycast(nearTheTop, Vector3.up, out var hit, 0.4f);

            Assert.That(hitSomething, Is.True, "the chimney stops short of the roof");
            Assert.That(hit.collider.transform.IsChildOf(cabin.transform), Is.True, $"hit {hit.collider.name}, not the roof");
        }

        [Test]
        [TestCase("Lareira", TestName = "TheFireplace_GoesOutAndRelights")]
        [TestCase("Luminaria", TestName = "TheHangingLamp_TurnsOffAndOn")]
        [TestCase("Lamparina", TestName = "TheLantern_TurnsOffAndOn")]
        public void Interacting_TurnsItOffAndBackOn(string name)
        {
            Place();
            var target = fireplaceAndLamps.transform.Find(name);
            var onOff = target.GetComponent<OnOffSwitch>();
            Assert.That(IsLit(target), Is.True, "it doesn't start lit");

            onOff.Interact();
            Assert.That(IsLit(target), Is.False, "it didn't go out");

            onOff.Interact();
            Assert.That(IsLit(target), Is.True, "it didn't light again");
        }

        void Place()
        {
            fireplaceAndLamps = Object.Instantiate(FireplaceAndLampsPrefab, AwayFromOtherTests, Quaternion.identity);
            Physics.SyncTransforms();
        }

        void PlaceCabin()
        {
            cabin = Object.Instantiate(CabinPrefab, AwayFromOtherTests, Quaternion.identity);
            Physics.SyncTransforms();
        }

        static Renderer Chimney(GameObject root) =>
            root.GetComponentsInChildren<Renderer>().Single(r => r.name == "Chamine");

        // A bulb, a flame or embers: anything with an emissive material.
        static Renderer[] GlowingParts(Transform root) =>
            root.GetComponentsInChildren<Renderer>().Where(r => !(r is ParticleSystemRenderer))
                .Where(r => r.sharedMaterials.Any(m => m != null && m.IsKeywordEnabled("_EMISSION"))).ToArray();

        // Anything giving light: a light, fire particles, or a glowing part.
        static bool IsLit(Transform root) =>
            root.GetComponentsInChildren<Light>().Any(l => l.enabled)
            || root.GetComponentsInChildren<ParticleSystem>().Any()
            || GlowingParts(root).Any();
    }
}
