using System.Collections;
using CabinInTheWoods.Music;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CabinInTheWoods.Tests
{
    /// <summary>
    /// The background music across the start menu, the game and the pause menu.
    /// An InputTestFixture, so the test's own keyboard opens the pause menu.
    /// </summary>
    public class MusicTests : InputTestFixture
    {
        const string MainMenuScenePath = "Assets/_Project/Scenes/MenuInicial.unity";
        const string MainScenePath = "Assets/_Project/Scenes/Principal.unity";

        Keyboard keyboard;

        public override void Setup()
        {
            base.Setup();
            // The music outlives scenes, so earlier tests that loaded a scene may have left theirs playing.
            RemoveTheMusic();
            keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.AddDevice<Mouse>();
        }

        public override void TearDown()
        {
            RemoveTheMusic();
            base.TearDown();
        }

        static void RemoveTheMusic()
        {
            foreach (var music in Object.FindObjectsByType<MusicPlayer>(FindObjectsSortMode.None))
                Object.DestroyImmediate(music.gameObject);
        }

        [UnityTest]
        public IEnumerator BackToTheMenuAndIniciarAgain_TheSameSingleMusicCarriesOn()
        {
            yield return LoadScene(MainMenuScenePath);
            var music = Object.FindAnyObjectByType<MusicPlayer>();
            Assert.That(music, Is.Not.Null, "no music on the start menu");

            yield return ClickAndWait("Iniciar");
            yield return PressEsc();
            yield return ClickAndWait("VoltarAoMenu");
            yield return ClickAndWait("Iniciar");

            var players = Object.FindObjectsByType<MusicPlayer>(FindObjectsSortMode.None);
            Assert.That(players, Has.Length.EqualTo(1), "music players");
            Assert.That(players[0], Is.SameAs(music), "the music from the start menu was replaced");
        }

        [UnityTest]
        public IEnumerator InThePauseMenu_TheGameSoundsStop_ButNotTheMusic()
        {
            yield return LoadScene(MainScenePath);

            yield return PressEsc();

            Assert.That(AudioListener.pause, Is.True, "game sounds while paused");
            var music = Object.FindAnyObjectByType<MusicPlayer>().GetComponent<AudioSource>();
            Assert.That(music.ignoreListenerPause, Is.True, "music while paused");
        }

        static IEnumerator LoadScene(string path)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
        }

        static IEnumerator ClickAndWait(string button)
        {
            MenuButtons.Click(button);
            // A scene loaded by a button is in place two frames later.
            yield return null;
            yield return null;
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
