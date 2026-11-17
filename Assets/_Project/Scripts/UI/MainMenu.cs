using UnityEngine;
using UnityEngine.SceneManagement;

namespace CabinInTheWoods.UI
{
    /// <summary>
    /// Start screen: Iniciar loads the cabin's scene, Sair closes the program.
    /// The cursor is free here: the player locks it only while it is in a scene.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] string gameScene = "Principal";

        /// <summary>Iniciar: starts the game.</summary>
        public void StartGame()
        {
            SceneManager.LoadScene(gameScene);
        }

        /// <summary>Sair: closes the program.</summary>
        public void Quit()
        {
            Game.Quit();
        }
    }
}
