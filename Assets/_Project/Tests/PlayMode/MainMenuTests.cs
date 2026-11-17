using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CabinInTheWoods.Tests
{
    // An input test fixture, so the menu's UI input stays inside the test and doesn't break the next ones.
    public class MainMenuTests : InputTestFixture
    {
        const string MainMenuScenePath = "Assets/_Project/Scenes/MenuInicial.unity";

        [UnityTest]
        public IEnumerator ClickingSairThenNao_AsksFirstAndStaysOnTheMenu()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                MainMenuScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;

            MenuButtons.Click("Sair");
            yield return null;
            Assert.That(MenuButtons.IsShown("Sim"), Is.True, "asks before quitting");

            MenuButtons.Click("Nao");
            yield return null;
            Assert.That(MenuButtons.IsShown("Sim"), Is.False, "question closed");
            Assert.That(MenuButtons.IsShown("Iniciar"), Is.True, "still on the menu");
        }
    }
}
