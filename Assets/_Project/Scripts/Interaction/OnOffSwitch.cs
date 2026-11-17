using UnityEngine;

namespace CabinInTheWoods.Interaction
{
    /// <summary>
    /// Generic on/off switch for a lamp or the fireplace: interacting turns the switched objects
    /// (lights, flames, fire particles, fire sound) on or off together.
    /// Put it on the object's root, with at least one collider on it or on a child.
    /// </summary>
    public class OnOffSwitch : MonoBehaviour, IInteractable
    {
        [Tooltip("Hint while off, completing \"Pressione E para…\", for example \"ligar a luminária\".")]
        [SerializeField] string turnOnHint;
        [Tooltip("Hint while on, for example \"desligar a luminária\".")]
        [SerializeField] string turnOffHint;
        [SerializeField] bool startsOn;
        [Tooltip("Active only while on. Deactivating them also stops their particles and sounds.")]
        [SerializeField] GameObject[] switchedObjects;
        [Tooltip("Optional sound played on each switch, such as a click. Put it on the lamp itself, so the sound comes from there.")]
        [SerializeField] AudioSource switchSound;

        Switch state;

        public string Hint => state.Hint;

        void Awake()
        {
            state = new Switch(turnOnHint, turnOffHint, startsOn);
            ShowState();
        }

        public void Interact()
        {
            state.Interact();
            ShowState();
            if (switchSound != null)
                switchSound.Play();
        }

        void ShowState()
        {
            foreach (var switchedObject in switchedObjects)
                switchedObject.SetActive(state.IsOn);
        }
    }
}
