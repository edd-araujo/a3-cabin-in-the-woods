using System.Collections;
using CabinInTheWoods.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CabinInTheWoods.Tests
{
    public class PlayerMovementTests : InputTestFixture
    {
        const string TestScenePath = "Assets/_Project/Tests/PlayMode/CenaDeTeste.unity";

        Keyboard keyboard;

        public override void Setup()
        {
            base.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.AddDevice<Mouse>();
        }

        [UnityTest]
        public IEnumerator PressingW_MovesThePlayerForward()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                TestScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            var player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            yield return new WaitForSeconds(0.2f); // let the player settle on the ground
            var start = player.position;

            Press(keyboard.wKey);
            yield return new WaitForSeconds(0.5f);
            Release(keyboard.wKey);

            var moved = player.position - start;
            Assert.That(Vector3.Dot(moved, player.forward), Is.GreaterThan(0.5f), "forward distance");
            Assert.That(Vector3.Dot(moved, player.right), Is.EqualTo(0f).Within(0.05f), "sideways distance");
        }
    }
}
