using UnityEngine;
using UnityEngine.InputSystem;

namespace CabinInTheWoods.Interaction
{
    /// <summary>
    /// Finds the interactive object the player is looking at, within reach, shows its hint,
    /// and interacts with it when the Interact key (E) is pressed.
    /// </summary>
    public class Interactor : MonoBehaviour
    {
        [SerializeField] InputActionReference interactAction;
        [Tooltip("Where the player looks from: the camera.")]
        [SerializeField] Transform head;
        [Tooltip("How far, in meters, the player can reach.")]
        [SerializeField] float reach = 2f;
        [SerializeField] InteractionHint hint;

        void OnEnable()
        {
            interactAction.action.Enable();
        }

        void OnDisable()
        {
            if (hint != null) // already destroyed when the scene unloads
                hint.Hide();
        }

        void Update()
        {
            var target = FindTarget();
            if (target == null)
            {
                hint.Hide();
                return;
            }

            if (interactAction.action.WasPressedThisFrame())
                target.Interact();
            hint.Show(target.Hint);
        }

        IInteractable FindTarget()
        {
            // Walls and furniture block the ray too, so nothing is reachable through them.
            if (!Physics.Raycast(head.position, head.forward, out var hit, reach, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
                return null;
            return hit.collider.GetComponentInParent<IInteractable>();
        }
    }
}
