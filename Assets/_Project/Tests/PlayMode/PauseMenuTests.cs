using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CabinInTheWoods.Tests
{
    public class PauseMenuTests : InputTestFixture
    {
        const string TestScenePath = "Assets/_Project/Tests/PlayMode/CenaDeTeste.unity";

        Keyboard keyboard;
        bool cursorCanLock;

        public override void Setup()
        {
            base.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.AddDevice<Mouse>();
        }

        [UnityTest]
        public IEnumerator PressingEsc_PausesTheGameAndFreesTheCursor()
        {
            yield return LoadTestScene();

            yield return PressEsc();

            Assert.That(Time.timeScale, Is.EqualTo(0f), "game time");
            AssertCursorLocked(false);
        }

        [UnityTest]
        public IEnumerator ClickingContinuar_ResumesTheGameAndLocksTheCursorAgain()
        {
            yield return LoadTestScene();
            yield return PressEsc();

            MenuButtons.Click("Continuar");
            yield return null;

            Assert.That(Time.timeScale, Is.EqualTo(1f), "game time");
            AssertCursorLocked(true);
        }

        [UnityTest]
        public IEnumerator Pausing_StopsTheSoundsUntilContinuar()
        {
            yield return LoadTestScene();

            yield return PressEsc();
            Assert.That(AudioListener.pause, Is.True, "sounds while paused");

            MenuButtons.Click("Continuar");
            yield return null;
            Assert.That(AudioListener.pause, Is.False, "sounds after Continuar");
        }

        [UnityTest]
        public IEnumerator ClickingSairThenNao_AsksFirstAndStaysPaused()
        {
            yield return LoadTestScene();
            yield return PressEsc();

            MenuButtons.Click("Sair");
            yield return null;
            Assert.That(MenuButtons.IsShown("Sim"), Is.True, "asks before quitting");

            MenuButtons.Click("Nao");
            yield return null;
            Assert.That(MenuButtons.IsShown("Sim"), Is.False, "question closed");
            Assert.That(MenuButtons.IsShown("Continuar"), Is.True, "pause menu still open");
            Assert.That(Time.timeScale, Is.EqualTo(0f), "game time");
        }

        IEnumerator LoadTestScene()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                TestScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            // The player starts with the cursor locked, but Unity only keeps it locked in a focused game window:
            // from the command line (batch mode) it always reports it free.
            cursorCanLock = Cursor.lockState == CursorLockMode.Locked;
        }

        void AssertCursorLocked(bool locked)
        {
            Assert.That(Cursor.visible, Is.EqualTo(!locked), "cursor visible");
            if (cursorCanLock)
                Assert.That(Cursor.lockState, Is.EqualTo(locked ? CursorLockMode.Locked : CursorLockMode.None),
                    "cursor lock");
        }

        IEnumerator PressEsc()
        {
            // Queued, so the key goes down in the frame's own input update, as when a player presses it.
            Press(keyboard.escapeKey, queueEventOnly: true);
            yield return null;
            Release(keyboard.escapeKey, queueEventOnly: true);
            yield return null;
        }
    }
}
