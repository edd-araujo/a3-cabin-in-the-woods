using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace CabinInTheWoods.Tests
{
    /// <summary>
    /// Menu buttons found by name, as the player sees them.
    /// </summary>
    static class MenuButtons
    {
        public static void Click(string name)
        {
            var button = Shown().Single(b => b.name == name);
            button.onClick.Invoke();
        }

        public static bool IsShown(string name) => Shown().Any(b => b.name == name);

        // Hidden buttons are inactive, so they are not found.
        static Button[] Shown() => Object.FindObjectsByType<Button>(FindObjectsSortMode.None);
    }
}
