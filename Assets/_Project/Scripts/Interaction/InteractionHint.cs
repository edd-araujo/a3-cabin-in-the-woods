using UnityEngine;
using UnityEngine.UI;

namespace CabinInTheWoods.Interaction
{
    /// <summary>
    /// On-screen hint such as "Pressione E para abrir a porta".
    /// </summary>
    public class InteractionHint : MonoBehaviour
    {
        [SerializeField] Text label;

        string shownHint;

        void Awake()
        {
            Hide();
        }

        /// <param name="hint">What interacting will do, for example "abrir a porta".</param>
        public void Show(string hint)
        {
            if (hint == shownHint)
                return;
            shownHint = hint;
            label.text = $"Pressione E para {hint}";
            label.enabled = true;
        }

        public void Hide()
        {
            shownHint = null;
            label.enabled = false;
        }
    }
}
