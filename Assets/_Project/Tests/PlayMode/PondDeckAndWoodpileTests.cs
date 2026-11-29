using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CabinInTheWoods.Tests
{
    // An InputTestFixture, like the other tests that load the test scene: its player's controls
    // must not stay hooked to the real input system once the test is over.
    public class PondDeckAndWoodpileTests : InputTestFixture
    {
        const string PondAndDeckPrefabPath = "Assets/_Project/Prefabs/Exterior/LagoEDeque.prefab";
        const string ModelsFolder = "Assets/_Project/Art/Models/";
        const string GroundPrefabPath = "Assets/_Project/Prefabs/Exterior/Terreno.prefab";
        const string PlayerPrefabPath = "Assets/_Project/Prefabs/Jogador.prefab";
        const string TestScenePath = "Assets/_Project/Tests/PlayMode/CenaDeTeste.unity";
        const string CabinPrefabPath = "Assets/_Project/Prefabs/Cabana.prefab";

        // The test scene's player and floor are at the origin, so the clearing goes up somewhere else.
        static readonly Vector3 AwayFromThePlayer = new Vector3(0f, 0f, 200f);

        // Positions below are in the clearing's own space (cabin at the origin, front door facing -Z).
        // The deck runs from the pond's bank, toward the trail, out over the water toward the pond's center.
        static readonly Vector3 DeckStart = new Vector3(-4.57f, 0f, -5.10f);
        static readonly Vector3 DeckTip = new Vector3(-7.21f, 0f, -8.10f);
        const float DeckTop = 0.18f;
        // Same as the player's controller (FirstPersonController).
        const float WalkingSpeed = 3.5f;          // meters per second
        const float GroundedVerticalSpeed = -2f;  // keeps the body pressed to the ground
        const float Gravity = -9.81f;

        GameObject ground;
        GameObject pondAndDeck;

        static GameObject PondAndDeckPrefab => AssetDatabase.LoadAssetAtPath<GameObject>(PondAndDeckPrefabPath);

        static Vector3 DeckDirection => (DeckTip - DeckStart).normalized;

        static CharacterController PlayerBody =>
            AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath).GetComponent<CharacterController>();

        [Test]
        public void ThePondTheDeckAndTheWoodpile_AreBuiltFromTheModels_WithNoGrayBoxesLeft()
        {
            var meshFilters = PondAndDeckPrefab.GetComponentsInChildren<MeshFilter>(true);

            Assert.That(meshFilters, Is.Not.Empty);
            foreach (var meshFilter in meshFilters)
                Assert.That(AssetDatabase.GetAssetPath(meshFilter.sharedMesh), Does.StartWith(ModelsFolder),
                    $"{meshFilter.name} is still a gray box");
        }

        [UnityTest]
        public IEnumerator FromTheBank_ThePlayerWalksAlongTheDeckToItsTip()
        {
            yield return PlaceTheClearing();
            var walker = PlacePlayerBody(DeckStart - DeckDirection * 1.5f);
            var nearTheTip = DeckTip - DeckDirection * 0.5f;

            WalkToward(walker, nearTheTip, seconds: 6f);

            var feet = Local(walker.transform.position);
            Assert.That(Vector2.Distance(Flat(feet), Flat(nearTheTip)), Is.LessThan(0.3f), $"stopped at {feet}");
            Assert.That(feet.y, Is.EqualTo(DeckTop).Within(0.1f), "the player isn't standing on the deck");
        }

        // From the middle of the deck, or near its tip, walking 3 m off it.
        [UnityTest]
        [TestCase(0.5f, 90f, ExpectedResult = null, TestName = "OffTheDecksRightSide_ThePlayerCantStep")]
        [TestCase(0.5f, -90f, ExpectedResult = null, TestName = "OffTheDecksLeftSide_ThePlayerCantStep")]
        [TestCase(0.85f, 0f, ExpectedResult = null, TestName = "OffTheDecksTip_ThePlayerCantStep")]
        public IEnumerator OffTheDeck_ThePlayerCantStep(float partWayOut, float turn)
        {
            yield return PlaceTheClearing();
            var spot = Vector3.Lerp(DeckStart, DeckTip, partWayOut);
            var walker = PlacePlayerBody(spot);
            var away = spot + Quaternion.Euler(0f, turn, 0f) * DeckDirection * 3f;

            WalkToward(walker, away, seconds: 3f);

            var feet = Local(walker.transform.position);
            Assert.That(feet.y, Is.EqualTo(DeckTop).Within(0.1f), $"the player fell off the deck, to {feet}");
        }

        // From the bank about 6 m out from the pond's center (as in ClearingTerrainTests), walking at the center.
        // Near the deck, a walk may end against the deck's side walls, or on the deck itself: neither is the water.
        [UnityTest]
        public IEnumerator FromAllAroundThePond_ThePlayerCantWalkIntoTheWater()
        {
            yield return PlaceTheClearing();
            var pondCenter = new Vector3(-8f, 0f, -9f);
            var water = Part(pondAndDeck.transform, "Lago/Modelo/Agua").GetComponent<Renderer>().bounds.max.y;

            // Every 15 degrees: the shore's wall is made of many short pieces, and any gap between two would show.
            for (var degrees = 0; degrees < 360; degrees += 15)
            {
                var radians = degrees * Mathf.Deg2Rad;
                var bank = pondCenter + new Vector3(6.2f * Mathf.Cos(radians), 0f, 5.2f * Mathf.Sin(radians));
                var walker = PlacePlayerBody(bank);

                for (var time = 0f; time < 6f; time += 0.2f)
                {
                    WalkToward(walker, pondCenter, seconds: 0.2f);
                    var feet = walker.transform.position;
                    var somethingUnder = Physics.Raycast(feet + Vector3.up * 0.5f, Vector3.down, out var under, 3f);
                    Assert.That(somethingUnder, Is.True, $"from {degrees} degrees, nothing under the player at {Local(feet)}");
                    Assert.That(under.point.y, Is.GreaterThan(water),
                        $"from {degrees} degrees, the player walked into the water at {Local(feet)}");
                }
                Object.DestroyImmediate(walker.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator TheWoodpile_StandsAgainstTheCabinsRightWall_WithoutCuttingIntoIt()
        {
            yield return PlaceTheClearing();
            var cabin = PlaceTheCabin();
            var pile = Part(Woodpile, "Pilha").GetComponent<Collider>();
            var walls = cabin.GetComponentsInChildren<Renderer>().Single(r => r.name == "Paredes").bounds;

            var gap = pile.bounds.min.x - walls.max.x;

            Assert.That(gap, Is.InRange(0f, 0.4f), "the woodpile isn't against the right wall");
            Assert.That(pile.bounds.min.z, Is.GreaterThan(walls.min.z), "the woodpile sticks out past the front");
            Assert.That(pile.bounds.max.z, Is.LessThan(walls.max.z), "the woodpile sticks out past the back");
            foreach (var part in cabin.GetComponentsInChildren<Collider>())
                Assert.That(Physics.ComputePenetration(pile, pile.transform.position, pile.transform.rotation,
                        part, part.transform.position, part.transform.rotation, out _, out _),
                    Is.False, $"the woodpile cuts into {part.name}");
        }

        [UnityTest]
        public IEnumerator TheWoodpile_RestsOnTheGround()
        {
            yield return PlaceTheClearing();
            var model = Part(Woodpile, "Modelo").GetComponentInChildren<Renderer>().bounds;
            var terrain = ground.GetComponentInChildren<TerrainCollider>();

            var groundFound = terrain.Raycast(new Ray(new Vector3(model.center.x, 10f, model.center.z), Vector3.down),
                out var floor, 20f);

            Assert.That(groundFound, Is.True, "no ground under the woodpile");
            Assert.That(model.min.y, Is.EqualTo(floor.point.y).Within(0.06f), "the woodpile floats or sinks");
        }

        // Walking at the stack from the yard on the cabin's right, and at the chopping block from the front.
        // The body is lifted just past the highest step the player can take, so a hit also means
        // the player can't step up onto it.
        [UnityTest]
        [TestCase("Pilha", 5.5f, -1.4f, -1f, 0f, ExpectedResult = null, TestName = "TheWoodpile_StopsThePlayer")]
        [TestCase("Toco", 5.0f, -4.5f, 0f, 1f, ExpectedResult = null, TestName = "TheChoppingBlock_StopsThePlayer")]
        public IEnumerator APartOfTheWoodpile_StopsThePlayer(string part, float x, float z, float towardX, float towardZ)
        {
            yield return PlaceTheClearing();
            PlaceTheCabin();
            var body = PlayerBody;
            var feet = AwayFromThePlayer + new Vector3(x, body.stepOffset + 0.01f, z);
            var bottom = feet + Vector3.up * body.radius;
            var top = feet + Vector3.up * (body.height - body.radius);

            var blocked = Physics.CapsuleCast(bottom, top, body.radius, new Vector3(towardX, 0f, towardZ), out var hit, 2.5f);

            Assert.That(blocked, Is.True, $"the player walked through the {part}");
            Assert.That(hit.collider.name, Is.EqualTo(part), $"hit {hit.collider.name}, not the {part}");
            Assert.That(hit.collider.transform.IsChildOf(Woodpile), Is.True, $"{hit.collider.name} isn't part of the woodpile");
        }

        Transform Woodpile => Part(pondAndDeck.transform, "PilhaDeLenha");

        static Transform Part(Transform root, string path)
        {
            var part = root.Find(path);
            Assert.That(part, Is.Not.Null, $"no {path} in {root.name}");
            return part;
        }

        // The cabin, at the clearing's origin as in the main scene.
        static GameObject PlaceTheCabin()
        {
            var cabin = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(CabinPrefabPath),
                AwayFromThePlayer, Quaternion.identity);
            Physics.SyncTransforms();
            return cabin;
        }

        IEnumerator PlaceTheClearing()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                TestScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            ground = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(GroundPrefabPath),
                AwayFromThePlayer, Quaternion.identity);
            pondAndDeck = Object.Instantiate(PondAndDeckPrefab, AwayFromThePlayer, Quaternion.identity);
            Physics.SyncTransforms();
        }

        // A body like the player's, standing on whatever is under the given spot.
        static CharacterController PlacePlayerBody(Vector3 spot)
        {
            var player = PlayerBody;
            var above = AwayFromThePlayer + spot + Vector3.up * 5f;
            var floorFound = Physics.Raycast(above, Vector3.down, out var floor, 10f);
            Assert.That(floorFound, Is.True, $"nothing to stand on at {spot}");
            var body = new GameObject("Corpo").AddComponent<CharacterController>();
            body.enabled = false;
            body.height = player.height;
            body.radius = player.radius;
            body.center = player.center;
            body.stepOffset = player.stepOffset;
            body.slopeLimit = player.slopeLimit;
            body.skinWidth = player.skinWidth;
            body.transform.position = floor.point + Vector3.up * 0.02f;
            body.enabled = true;
            return body;
        }

        // Walks the body straight at a spot (in the clearing's space), moving and falling the way the player's controller does.
        static void WalkToward(CharacterController body, Vector3 spot, float seconds)
        {
            const float step = 0.02f;
            var fall = 0f;
            for (var time = 0f; time < seconds; time += step)
            {
                var toTheSpot = Flat(spot) - Flat(Local(body.transform.position));
                var direction = toTheSpot.magnitude < 0.05f ? Vector3.zero : new Vector3(toTheSpot.x, 0f, toTheSpot.y).normalized;
                if (body.isGrounded && fall < 0f)
                    fall = GroundedVerticalSpeed;
                fall += Gravity * step;
                body.Move((direction * WalkingSpeed + Vector3.up * fall) * step);
            }
        }

        static Vector3 Local(Vector3 world) => world - AwayFromThePlayer;
        static Vector2 Flat(Vector3 point) => new Vector2(point.x, point.z);
    }
}
