using UnityEngine;

namespace CabinInTheWoods.UI
{
    /// <summary>
    /// The program as a whole, for what both menus do to it.
    /// </summary>
    public static class Game
    {
        /// <summary>Closes the program. In the Unity editor, where it cannot close, it stops Play Mode instead.</summary>
        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
    }
}
