using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CabinInTheWoods.Interaction;
using CabinInTheWoods.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CabinInTheWoods.Tests
{
    /// <summary>
    /// The finished main scene, played the way the evaluator will: with the keyboard and mouse,
    /// from the start menu into the cabin.
    /// An InputTestFixture, so the player's controls are driven by the test's own keyboard and mouse
    /// and don't stay hooked to the real input system once the test is over.
    /// </summary>
    public class MainSceneTests : InputTestFixture
    {
        const string MainMenuScenePath = "Assets/_Project/Scenes/MenuInicial.unity";
        const string MainScenePath = "Assets/_Project/Scenes/Principal.unity";

        // Positions below are in the main scene, cabin at the origin with its door facing -Z (the trail).
        const float DoorZ = -2.43f;      // the closed door's outside face
        const float RoomFloor = 0.32f;   // the cabin's floor, on its stone base
        // Stopped by the closed door: no farther from it than half a body (0.3 m) and the door step.
        const float AtTheDoor = 0.8f;
        // Well past the door: inside the room.
        const float InsideTheRoom = 1f;

        // From where the player starts, the door is straight ahead, about 11 m away: at 3.5 m/s,
        // a little over 3 s of walking. Holding W longer just keeps the player pressed against the door.
        const float WalkUpTheTrail = 4.5f;
        const float WalkIntoTheRoom = 1.5f;
        const float DoorSwing = 1f; // well past the door's swing time

        Keyboard keyboard;
        Mouse mouse;
        readonly List<string> console = new List<string>();

        public override void Setup()
        {
            base.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            console.Clear();
            Application.logMessageReceived += WriteToConsole;
        }

        public override void TearDown()
        {
            Application.logMessageReceived -= WriteToConsole;
            base.TearDown();
        }

        void WriteToConsole(string message, string stackTrace, LogType type) => console.Add($"{type}: {message}");

        [UnityTest]
        public IEnumerator FromTheStartMenu_ThePlayerWalksIntoTheCabin_WithNothingInTheConsole()
        {
            yield return LoadScene(MainMenuScenePath);

            MenuButtons.Click("Iniciar");
            yield return null;
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Principal"), "Iniciar didn't open the cabin's scene");
            var player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            var eyes = player.GetComponentInChildren<Camera>();
            yield return new WaitForSeconds(0.3f); // let the player settle on the ground
            // From the command line Unity draws nothing unless asked: draw what the player sees,
            // at the start and inside, so that messages from drawing the scene show up too.
            eyes.Render();

            yield return HoldKey(keyboard.wKey, WalkUpTheTrail);

            Assert.That(player.position.z, Is.InRange(DoorZ - AtTheDoor, DoorZ), "the player didn't stop at the closed door");
            Assert.That(HintShown(), Is.EqualTo("Pressione E para abrir a porta"));

            yield return TapKey(keyboard.eKey);
            yield return new WaitForSeconds(DoorSwing);
            yield return HoldKey(keyboard.wKey, WalkIntoTheRoom);

            Assert.That(player.position.z, Is.GreaterThan(DoorZ + InsideTheRoom), "the player didn't get into the cabin");
            Assert.That(player.position.y, Is.EqualTo(RoomFloor).Within(0.1f), "the player isn't standing on the cabin's floor");

            eyes.Render();
            Assert.That(console, Is.Empty, "messages in the Console");
        }

        // From a spot in the room, within reach of it, the player looks at each lit thing and presses E twice.
        [UnityTest]
        [TestCase("Luminaria", 0f, -0.9f, ExpectedResult = null, TestName = "InTheCabin_EPutsOutAndRelightsTheHangingLamp")]
        [TestCase("Lamparina", -0.2f, -1.0f, ExpectedResult = null, TestName = "InTheCabin_EPutsOutAndRelightsTheLanternOnTheTable")]
        [TestCase("Lareira", 1.3f, 0.5f, ExpectedResult = null, TestName = "InTheCabin_EPutsOutAndRelightsTheFireplace")]
        public IEnumerator InTheCabin_EPutsOutAndRelights(string switchName, float x, float z)
        {
            yield return LoadScene(MainScenePath);
            var player = Object.FindAnyObjectByType<FirstPersonController>();
            var target = Object.FindObjectsByType<OnOffSwitch>(FindObjectsSortMode.None).Single(s => s.name == switchName);
            Assert.That(IsLit(target), Is.True, "it doesn't start lit");
            yield return Teleport(player, new Vector3(x, RoomFloor, z));

            yield return LookAt(player, AimAt(target));
            yield return TapKey(keyboard.eKey);
            Assert.That(IsLit(target), Is.False, "E didn't put it out");

            yield return TapKey(keyboard.eKey);
            Assert.That(IsLit(target), Is.True, "E didn't light it again");
            Assert.That(console, Is.Empty, "messages in the Console");
        }

        [UnityTest]
        public IEnumerator InTheCabinsScene_EscPausesTheGame()
        {
            yield return LoadScene(MainScenePath);

            yield return TapKey(keyboard.escapeKey);
            Assert.That(Time.timeScale, Is.EqualTo(0f), "game time while paused");
            Assert.That(MenuButtons.IsShown("Continuar"), Is.True, "pause menu");

            MenuButtons.Click("Continuar");
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(1f), "game time after Continuar");
            Assert.That(MenuButtons.IsShown("Continuar"), Is.False, "pause menu after Continuar");
            Assert.That(console, Is.Empty, "messages in the Console");
        }

        // Moving the body itself, not walking: the controller moves only by walking.
        static IEnumerator Teleport(FirstPersonController player, Vector3 feet)
        {
            var body = player.GetComponent<CharacterController>();
            body.enabled = false;
            player.transform.position = feet + Vector3.up * 0.02f;
            body.enabled = true;
            yield return new WaitForSeconds(0.2f); // let the player settle on the floor
        }

        // Where to look: the middle of what the player can touch on it.
        static Vector3 AimAt(OnOffSwitch target)
        {
            var colliders = target.GetComponentsInChildren<Collider>();
            var bounds = colliders[0].bounds;
            foreach (var collider in colliders)
                bounds.Encapsulate(collider.bounds);
            return bounds.center;
        }

        // Turns the player's head toward a point by moving the mouse, a step at a time,
        // since how far a pixel turns the head is the controller's business.
        IEnumerator LookAt(FirstPersonController player, Vector3 point)
        {
            var head = player.GetComponentInChildren<Camera>().transform;
            for (var step = 0; step < 10; step++)
            {
                var wanted = point - head.position;
                var yaw = Vector3.SignedAngle(Flat(head.forward), Flat(wanted), Vector3.up);
                var pitch = Mathf.Atan2(wanted.y, Flat(wanted).magnitude) * Mathf.Rad2Deg
                            - Mathf.Asin(head.forward.y) * Mathf.Rad2Deg;
                if (Mathf.Abs(yaw) < 0.5f && Mathf.Abs(pitch) < 0.5f)
                    yield break;
                // About 10 pixels per degree, the player's default sensitivity; the next step corrects any difference.
                Set(mouse.delta, new Vector2(yaw, pitch) * 10f, queueEventOnly: true);
                yield return null;
                yield return null;
            }
            Assert.Fail($"couldn't look at {point}");
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        // Anything giving light: a light, or fire particles.
        static bool IsLit(OnOffSwitch target) =>
            target.GetComponentsInChildren<Light>().Any(l => l.enabled)
            || target.GetComponentsInChildren<ParticleSystem>().Any();

        static IEnumerator LoadScene(string path)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null; // let the scene's objects start
        }

        IEnumerator TapKey(KeyControl key) => HoldKey(key, 0f);

        IEnumerator HoldKey(KeyControl key, float seconds)
        {
            // Queued, so the key goes down in the frame's own input update, as when a player presses it.
            Press(key, queueEventOnly: true);
            yield return new WaitForSeconds(seconds);
            Release(key, queueEventOnly: true);
            yield return null;
        }

        static string HintShown()
        {
            var label = Object.FindAnyObjectByType<InteractionHint>().GetComponent<Text>();
            return label.enabled ? label.text : "";
        }
    }
}
