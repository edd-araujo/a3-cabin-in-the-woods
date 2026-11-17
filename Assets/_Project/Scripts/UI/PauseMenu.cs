using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CabinInTheWoods.UI
{
    /// <summary>
    /// Pause menu: the Pause key (Esc) stops game time, the sounds and the player, and shows the menu with the
    /// cursor free.
    /// Esc again, or Continuar, goes back to the game. Sair asks first; while it asks, Esc only closes the question.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] InputActionReference pauseAction;
        [Tooltip("Shown only while the game is paused.")]
        [SerializeField] GameObject menu;
        [Tooltip("Asked by Sair, over the menu.")]
        [SerializeField] QuitQuestion quitQuestion;
        [Tooltip("Player components that stop while the game is paused: walking, looking and interacting. " +
                 "The first-person controller frees the cursor while it is stopped.")]
        [SerializeField] Behaviour[] stoppedWhilePaused;
        [SerializeField] string mainMenuScene = "MenuInicial";

        bool paused;

        void Awake()
        {
            menu.SetActive(false);
            quitQuestion.Close();
        }

        void OnEnable()
        {
            pauseAction.action.Enable();
        }

        void OnDestroy()
        {
            // Game time and sound are global and outlive this scene: leaving them stopped would freeze
            // and mute the next one.
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        void Update()
        {
            if (!pauseAction.action.WasPressedThisFrame())
                return;
            if (quitQuestion.IsOpen)
                quitQuestion.Close();
            else if (paused)
                Resume();
            else
                Pause();
        }

        void Pause()
        {
            SetPaused(true);
        }

        /// <summary>Continuar: back to the game, with the cursor locked again.</summary>
        public void Resume()
        {
            SetPaused(false);
        }

        /// <summary>Voltar ao menu: leaves the game for the start screen.</summary>
        public void BackToMainMenu()
        {
            SceneManager.LoadScene(mainMenuScene); // game time starts again when this player is destroyed
        }

        void SetPaused(bool value)
        {
            paused = value;
            Time.timeScale = paused ? 0f : 1f;
            // Every sound pauses and later picks up where it stopped. A sound meant to keep playing over the menu
            // (music, button clicks) sets ignoreListenerPause on its AudioSource.
            AudioListener.pause = paused;
            foreach (var component in stoppedWhilePaused)
                component.enabled = !paused;
            menu.SetActive(paused);
        }
    }
}
