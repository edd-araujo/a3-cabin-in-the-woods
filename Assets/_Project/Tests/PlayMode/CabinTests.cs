using System.Collections;
using CabinInTheWoods.Interaction;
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
    public class CabinTests : InputTestFixture
    {
        const string TestScenePath = "Assets/_Project/Tests/PlayMode/CenaDeTeste.unity";
        const string CabinPrefabPath = "Assets/_Project/Prefabs/Cabana.prefab";
        const string PlayerPrefabPath = "Assets/_Project/Prefabs/Jogador.prefab";

        // The test scene's player stands at the origin, so the cabin goes up somewhere else.
        static readonly Vector3 AwayFromThePlayer = new Vector3(30f, 0f, 0f);

        // Positions below are in the cabin's own space: the front faces -Z (the trail),
        // the chimney is on +X, the floor of the room is 0.32 m up.
        static readonly Vector3 Hinge = new Vector3(-0.48f, 0.32f, -2.43f); // left side of the doorway
        const float DoorWidth = 0.96f;
        static readonly Vector3 OnTheStep = new Vector3(0.1f, 0f, -4.5f);
        const float IntoTheRoom = 4.5f;   // from the step to the middle of the room
        const float IntoTheCabin = 3.5f;  // from each wall test's start point to a spot inside the walls
        const float Feet = 0.4f;          // just above the stone base (0.3 m) and the door's threshold

        GameObject cabin;

        static GameObject CabinPrefab => AssetDatabase.LoadAssetAtPath<GameObject>(CabinPrefabPath);

        static CharacterController PlayerBody =>
            AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath).GetComponent<CharacterController>();

        [Test]
        public void TheCabin_IsBuiltFromTheModel_WithNoGrayBoxesLeft()
        {
            var grayBox = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            var meshFilters = CabinPrefab.GetComponentsInChildren<MeshFilter>(true);

            Assert.That(meshFilters, Is.Not.Empty);
            foreach (var meshFilter in meshFilters)
                Assert.That(meshFilter.sharedMesh, Is.Not.EqualTo(grayBox), $"{meshFilter.name} is still a gray box");
        }

        // Walking straight at a solid stretch of each wall.
        [UnityTest]
        [TestCase(-1.0f, -5.5f, 0f, 1f, ExpectedResult = null, TestName = "TheFrontWall_StopsThePlayer")]
        [TestCase(1.4f, 5.5f, 0f, -1f, ExpectedResult = null, TestName = "TheBackWall_StopsThePlayer")]
        [TestCase(-6.0f, 1.5f, 1f, 0f, ExpectedResult = null, TestName = "TheLeftWall_StopsThePlayer")]
        [TestCase(6.0f, 1.8f, -1f, 0f, ExpectedResult = null, TestName = "TheRightWall_StopsThePlayer")]
        public IEnumerator AWall_StopsThePlayer(float startX, float startZ, float directionX, float directionZ)
        {
            yield return PlaceCabin();
            var start = new Vector3(startX, 0f, startZ);
            var direction = new Vector3(directionX, 0f, directionZ);

            var blocked = WalkThePlayer(start, direction, IntoTheCabin, out var hit);

            Assert.That(blocked, Is.True, "the player walked through the wall");
            Assert.That(hit.collider.transform.IsChildOf(cabin.transform), Is.True, $"hit {hit.collider.name}, not the cabin");
        }

        [UnityTest]
        public IEnumerator TheClosedDoor_StopsThePlayer()
        {
            yield return PlaceCabin();

            var blocked = WalkThePlayer(OnTheStep, Vector3.forward, IntoTheRoom, out var hit);

            Assert.That(blocked, Is.True, "the player walked through the closed door");
            Assert.That(hit.collider.GetComponentInParent<SwingingDoor>(), Is.Not.Null, $"hit {hit.collider.name}, not the door");
        }

        [UnityTest]
        public IEnumerator TheOpenDoor_LetsThePlayerIn()
        {
            yield return PlaceCabin();

            yield return OpenTheDoor();

            var blocked = WalkThePlayer(OnTheStep, Vector3.forward, IntoTheRoom, out var hit);
            Assert.That(blocked, Is.False, $"the player bumped into {(blocked ? hit.collider.name : "")}");
        }

        [UnityTest]
        public IEnumerator TheDoor_SwingsIntoTheCabin_AroundItsHinge()
        {
            yield return PlaceCabin();
            // Open, the door stands along its hinge, reaching its full width into the room.
            var expectedMiddle = Hinge + Vector3.forward * (DoorWidth / 2);

            yield return OpenTheDoor();

            var door = cabin.GetComponentInChildren<SwingingDoor>().GetComponent<Renderer>();
            var middle = cabin.transform.InverseTransformPoint(door.bounds.center);
            Assert.That(middle.x, Is.EqualTo(expectedMiddle.x).Within(0.12f), "the door didn't stay on its hinge");
            Assert.That(middle.z, Is.EqualTo(expectedMiddle.z).Within(0.12f), "the door didn't swing into the room");
        }

        IEnumerator PlaceCabin()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                TestScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            cabin = Object.Instantiate(CabinPrefab, AwayFromThePlayer, Quaternion.identity);
            Physics.SyncTransforms();
        }

        IEnumerator OpenTheDoor()
        {
            cabin.GetComponentInChildren<SwingingDoor>().Interact();
            yield return new WaitForSeconds(1.5f); // well past the door's swing time
            Physics.SyncTransforms();
        }

        // Sweeps a capsule the size of the player's body, from a spot given in the cabin's space.
        bool WalkThePlayer(Vector3 start, Vector3 direction, float distance, out RaycastHit hit)
        {
            var body = PlayerBody;
            var feet = cabin.transform.TransformPoint(start) + Vector3.up * Feet;
            var bottom = feet + Vector3.up * body.radius;
            var top = feet + Vector3.up * (body.height - body.radius);
            return Physics.CapsuleCast(bottom, top, body.radius, cabin.transform.TransformDirection(direction),
                out hit, distance);
        }
    }
}
