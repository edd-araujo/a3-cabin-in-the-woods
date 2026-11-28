using UnityEngine;

namespace CabinInTheWoods.Interaction
{
    /// <summary>
    /// A door that swings open or closed around its hinge when the player interacts with it.
    /// Put it on an object whose pivot is the door's hinge (such as a modeled door with its pivot
    /// on the hinge), with the door's collider on that object or on a child.
    /// The door starts closed, in the rotation it has in the scene.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class SwingingDoor : MonoBehaviour, IInteractable
    {
        [Tooltip("Turn around the hinge, in degrees, when fully open. The sign picks the side it opens to.")]
        [SerializeField] float openAngle = -90f;
        [Tooltip("About how many seconds the door takes to swing open or closed.")]
        [SerializeField] float swingTime = 0.4f;
        [SerializeField] AudioClip openSound;
        [SerializeField] AudioClip closeSound;

        readonly Door door = new Door();
        AudioSource audioSource;
        Quaternion closedRotation;
        float angle;
        float angularSpeed;

        public string Hint => door.Hint;

        void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            closedRotation = transform.localRotation;
        }

        public void Interact()
        {
            door.Interact();
            audioSource.PlayOneShot(door.IsOpen ? openSound : closeSound);
        }

        void Update()
        {
            var targetAngle = door.IsOpen ? openAngle : 0f;
            angle = Mathf.SmoothDamp(angle, targetAngle, ref angularSpeed, swingTime);
            transform.localRotation = closedRotation * Quaternion.Euler(0f, angle, 0f);
        }
    }
}
