using System.Collections;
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
    public class PinesAndRocksTests : InputTestFixture
    {
        const string TestScenePath = "Assets/_Project/Tests/PlayMode/CenaDeTeste.unity";
        const string ExteriorPrefabs = "Assets/_Project/Prefabs/Exterior/";
        const string PlayerPrefabPath = "Assets/_Project/Prefabs/Jogador.prefab";
        const string VegetationPrefabPath = ExteriorPrefabs + "Vegetacao.prefab";

        // The test scene's player stands at the origin, so each piece goes up somewhere else.
        static readonly Vector3 AwayFromThePlayer = new Vector3(30f, 0f, 0f);
        const float StartDistance = 3f;  // from the piece's center, toward -X
        const float JustAboveTheGround = 0.05f;

        static CharacterController PlayerBody =>
            AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath).GetComponent<CharacterController>();

        // Walking straight at the piece's center, with the player's body.
        [UnityTest]
        [TestCase("Pinheiro1", ExpectedResult = null, TestName = "TheFirstPine_StopsThePlayerAtItsTrunk")]
        [TestCase("Pinheiro2", ExpectedResult = null, TestName = "TheSecondPine_StopsThePlayerAtItsTrunk")]
        [TestCase("Pinheiro3", ExpectedResult = null, TestName = "TheThirdPine_StopsThePlayerAtItsTrunk")]
        [TestCase("Pedra1", ExpectedResult = null, TestName = "TheFirstRock_StopsThePlayer")]
        [TestCase("Pedra2", ExpectedResult = null, TestName = "TheSecondRock_StopsThePlayer")]
        [TestCase("Pedra3", ExpectedResult = null, TestName = "TheThirdRock_StopsThePlayer")]
        public IEnumerator APiece_StopsThePlayer(string prefabName)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                TestScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            var piece = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(ExteriorPrefabs + prefabName + ".prefab"),
                AwayFromThePlayer, Quaternion.identity);
            Physics.SyncTransforms();

            var start = AwayFromThePlayer + Vector3.left * StartDistance + Vector3.up * JustAboveTheGround;
            var blocked = WalkThePlayer(start, Vector3.right, StartDistance, out var hit);

            Assert.That(blocked, Is.True, $"the player walked through {prefabName}");
            Assert.That(hit.collider.transform.IsChildOf(piece.transform), Is.True, $"hit {hit.collider.name}, not {prefabName}");
        }

        // From where the player starts in the main scene, along the trail to the cabin's door step: the player's
        // start, then the trail spots ClearingTerrainTests checks inside the clearing. The trail is level at y = 0 there.
        static readonly Vector3[] TrailFromTheStart =
        {
            new(0f, 0f, -13.5f), new(-0.51f, 0f, -10.45f), new(-0.70f, 0f, -7.95f),
            new(-0.51f, 0f, -5.45f), new(-0.05f, 0f, -2.95f),
        };

        [UnityTest]
        public IEnumerator TheTrail_FromWhereThePlayerStartsToTheDoorStep_HasNoTreeOrRockInTheWay()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                TestScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            // At the world origin, as in the main scene.
            var vegetation = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(VegetationPrefabPath));
            Physics.SyncTransforms();
            // The player steps over anything lower than its step, so only taller things are in the way.
            var overAStep = PlayerBody.stepOffset + 0.05f;

            for (var i = 0; i + 1 < TrailFromTheStart.Length; i++)
            {
                var from = TrailFromTheStart[i] + Vector3.up * overAStep;
                var leg = TrailFromTheStart[i + 1] - TrailFromTheStart[i];
                var blocked = WalkThePlayer(from, leg.normalized, leg.magnitude, out var hit)
                              && hit.collider.transform.IsChildOf(vegetation.transform);

                Assert.That(blocked, Is.False, $"{(blocked ? hit.collider.name : "")} is in the way after {TrailFromTheStart[i]}");
            }
        }

        // Sweeps a capsule the size of the player's body, its feet at `feet`.
        static bool WalkThePlayer(Vector3 feet, Vector3 direction, float distance, out RaycastHit hit)
        {
            var body = PlayerBody;
            var bottom = feet + Vector3.up * body.radius;
            var top = feet + Vector3.up * (body.height - body.radius);
            return Physics.CapsuleCast(bottom, top, body.radius, direction, out hit, distance);
        }
    }
}
