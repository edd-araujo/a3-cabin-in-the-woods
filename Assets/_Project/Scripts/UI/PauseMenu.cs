using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CabinInTheWoods.UI
{
    /// <summary>
    /// Pause menu: the Pause key (Esc) stops game time and the player, and shows the menu with the cursor free.
    /// Esc again, or Continuar, goes back to the game. Sair asks first; while it asks, Esc only closes the question.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] InputActionReference pauseAction;
        [Tooltip("Shown only while the game is paused.")]
        [SerializeField] GameObject menu;
        [Tooltip("\"Deseja sair do jogo?\" with Sim and Não, over the menu.")]
        [SerializeField] GameObject quitQuestion;
        [Tooltip("Player components that stop while the game is paused: walking, looking and interacting. " +
                 "The first-person controller frees the cursor while it is stopped.")]
        [SerializeField] Behaviour[] stoppedWhilePaused;
        [SerializeField] string mainMenuScene = "MenuInicial";

        bool paused;

        void Awake()
        {
            menu.SetActive(false);
            quitQuestion.SetActive(false);
        }

        void OnEnable()
        {
            pauseAction.action.Enable();
        }

        void OnDestroy()
        {
            // Game time is global and outlives this scene: leaving it stopped would freeze the next one.
            Time.timeScale = 1f;
        }

        void Update()
        {
            if (!pauseAction.action.WasPressedThisFrame())
                return;
            if (quitQuestion.activeSelf)
                CancelQuit();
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

        /// <summary>Sair: asks whether to close the program.</summary>
        public void AskToQuit()
        {
            quitQuestion.SetActive(true);
        }

        /// <summary>Não: back to the pause menu.</summary>
        public void CancelQuit()
        {
            quitQuestion.SetActive(false);
        }

        /// <summary>Sim: closes the program.</summary>
        public void Quit()
        {
            Game.Quit();
        }

        void SetPaused(bool value)
        {
            paused = value;
            Time.timeScale = paused ? 0f : 1f;
            foreach (var component in stoppedWhilePaused)
                component.enabled = !paused;
            menu.SetActive(paused);
        }
    }
}
