using UnityEngine;

namespace CabinInTheWoods.UI
{
    /// <summary>
    /// "Deseja sair do jogo?" with Sim and Não, asked by both menus' Sair button.
    /// </summary>
    public class QuitQuestion : MonoBehaviour
    {
        public bool IsOpen => gameObject.activeSelf;

        /// <summary>Sair: shows the question.</summary>
        public void Ask()
        {
            gameObject.SetActive(true);
        }

        /// <summary>Não: hides the question.</summary>
        public void Close()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Sim: closes the program. In the Unity editor, where it cannot close, it stops Play Mode instead.</summary>
        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
    }
}
