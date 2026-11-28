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
    public class FurnitureTests : InputTestFixture
    {
        const string TestScenePath = "Assets/_Project/Tests/PlayMode/CenaDeTeste.unity";
        const string FurniturePrefabPath = "Assets/_Project/Prefabs/Interior/Mobilia.prefab";
        const string CabinPrefabPath = "Assets/_Project/Prefabs/Cabana.prefab";
        const string PlayerPrefabPath = "Assets/_Project/Prefabs/Jogador.prefab";

        // The test scene's player stands at the origin, so the cabin goes up somewhere else.
        static readonly Vector3 AwayFromThePlayer = new Vector3(30f, 0f, 0f);

        // Positions below are in the cabin's own space (the furniture shares it): the front faces -Z,
        // the bed and the table are on the -X side, the floor of the room is 0.32 m up.
        static readonly Vector3 OnTheStep = new Vector3(0.1f, 0f, -4.5f);
        const float IntoTheRoom = 4.5f;   // from the step to the middle of the room
        const float PastThePiece = 2.5f;  // from each furniture test's start point, past the piece
        const float Floor = 0.32f;
        const float Feet = 0.4f;          // just above the room's floor

        GameObject furniture;
        GameObject cabin;

        static GameObject FurniturePrefab => AssetDatabase.LoadAssetAtPath<GameObject>(FurniturePrefabPath);

        static CharacterController PlayerBody =>
            AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath).GetComponent<CharacterController>();

        [TestCase("Cama", TestName = "TheBed_IsBuiltFromTheModel_WithNoGrayBoxesLeft")]
        [TestCase("Mesa", TestName = "TheTable_IsBuiltFromTheModel_WithNoGrayBoxesLeft")]
        [TestCase("Cadeira_1", TestName = "TheFirstChair_IsBuiltFromTheModel_WithNoGrayBoxesLeft")]
        [TestCase("Cadeira_2", TestName = "TheSecondChair_IsBuiltFromTheModel_WithNoGrayBoxesLeft")]
        public void APiece_IsBuiltFromTheModel_WithNoGrayBoxesLeft(string piece)
        {
            var grayBox = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            var meshFilters = Piece(FurniturePrefab, piece).GetComponentsInChildren<MeshFilter>(true);

            Assert.That(meshFilters, Is.Not.Empty);
            foreach (var meshFilter in meshFilters)
                Assert.That(meshFilter.sharedMesh, Is.Not.EqualTo(grayBox), $"{meshFilter.name} is still a gray box");
        }

        // Walking from the middle of the room toward the left wall, along a line that meets only that piece.
        // The body is lifted just past the highest step the player can take, so a hit also means
        // the player can't step up onto the piece.
        [UnityTest]
        [TestCase("Cama", -0.2f, 1.3f, ExpectedResult = null, TestName = "TheBed_StopsThePlayer")]
        [TestCase("Mesa", 0.6f, -1.05f, ExpectedResult = null, TestName = "TheTable_StopsThePlayer")]
        [TestCase("Cadeira_1", 0.6f, -1.8f, ExpectedResult = null, TestName = "TheFirstChair_StopsThePlayer")]
        [TestCase("Cadeira_2", 0.6f, -0.3f, ExpectedResult = null, TestName = "TheSecondChair_StopsThePlayer")]
        public IEnumerator APiece_StopsThePlayer(string piece, float startX, float startZ)
        {
            yield return PlaceTheRoom();
            var start = new Vector3(startX, 0f, startZ);
            var overAStep = Floor + PlayerBody.stepOffset + 0.01f;

            var blocked = WalkThePlayer(start, Vector3.left, PastThePiece, overAStep, out var hit);

            Assert.That(blocked, Is.True, $"the player walked through {piece}");
            Assert.That(hit.collider.transform.IsChildOf(Piece(furniture, piece)), Is.True,
                $"hit {hit.collider.name}, not {piece}");
        }

        [UnityTest]
        public IEnumerator TheWayIn_FromTheDoorToTheMiddleOfTheRoom_StaysClear()
        {
            yield return PlaceTheRoom();
            cabin.GetComponentInChildren<SwingingDoor>().Interact();
            yield return new WaitForSeconds(1.5f); // well past the door's swing time
            Physics.SyncTransforms();

            var blocked = WalkThePlayer(OnTheStep, Vector3.forward, IntoTheRoom, Feet, out var hit);

            Assert.That(blocked, Is.False, $"the player bumped into {(blocked ? hit.collider.name : "")}");
        }

        // The cabin with its furniture, as the main scene has them (both at the same spot).
        IEnumerator PlaceTheRoom()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                TestScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            cabin = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(CabinPrefabPath),
                AwayFromThePlayer, Quaternion.identity);
            furniture = Object.Instantiate(FurniturePrefab, AwayFromThePlayer, Quaternion.identity);
            Physics.SyncTransforms();
        }

        static Transform Piece(GameObject root, string name)
        {
            var piece = root.transform.Find(name);
            Assert.That(piece, Is.Not.Null, $"no {name} in the furniture");
            return piece;
        }

        // Sweeps a capsule the size of the player's body, from a spot given in the cabin's space,
        // with its feet `feetHeight` above the cabin's ground.
        bool WalkThePlayer(Vector3 start, Vector3 direction, float distance, float feetHeight, out RaycastHit hit)
        {
            var body = PlayerBody;
            var feet = cabin.transform.TransformPoint(start) + Vector3.up * feetHeight;
            var bottom = feet + Vector3.up * body.radius;
            var top = feet + Vector3.up * (body.height - body.radius);
            return Physics.CapsuleCast(bottom, top, body.radius, cabin.transform.TransformDirection(direction),
                out hit, distance);
        }
    }
}
