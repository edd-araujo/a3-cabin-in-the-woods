using System.Collections;
using CabinInTheWoods.Interaction;
using CabinInTheWoods.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CabinInTheWoods.Tests
{
    public class InteractorTests : InputTestFixture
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
        public IEnumerator PressingE_WhileFacingAnInteractiveObject_InteractsWithIt()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                TestScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            var head = Object.FindAnyObjectByType<FirstPersonController>().GetComponentInChildren<Camera>().transform;
            yield return new WaitForSeconds(0.2f); // let the player settle on the ground
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.transform.position = head.position + head.forward * 1.2f;
            Physics.SyncTransforms(); // otherwise its collider is still at the origin, under the player's feet
            var interactive = box.AddComponent<CountingInteractable>();
            yield return null;

            // Queued, so the key goes down in the frame's own input update, as when a player presses it.
            Press(keyboard.eKey, queueEventOnly: true);
            yield return null;
            Release(keyboard.eKey, queueEventOnly: true);
            yield return null;

            Assert.That(interactive.Interactions, Is.EqualTo(1));
        }

        class CountingInteractable : MonoBehaviour, IInteractable
        {
            public int Interactions { get; private set; }
            public string Hint => "testar";
            public void Interact() => Interactions++;
        }
    }
}
