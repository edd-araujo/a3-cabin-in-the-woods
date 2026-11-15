using UnityEngine;
using UnityEngine.InputSystem;

namespace CabinInTheWoods.Player
{
    /// <summary>
    /// First-person walking (WASD) and looking (mouse) with gravity and collision.
    /// The cursor stays locked and hidden while this component is enabled.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] InputActionReference moveAction;
        [SerializeField] InputActionReference lookAction;

        [Header("Camera")]
        [Tooltip("Child that holds the camera, at eye height.")]
        [SerializeField] Transform head;
        [Tooltip("Degrees turned per pixel of mouse movement.")]
        [SerializeField] float lookSensitivity = 0.1f;
        [SerializeField, Range(0f, 89f)] float maxPitch = 85f;

        [Header("Movement")]
        [Tooltip("Walking speed in meters per second.")]
        [SerializeField] float walkSpeed = 3.5f;
        [SerializeField] float gravity = -9.81f;

        // Small downward speed while grounded, so the controller stays glued to slopes and steps.
        const float GroundedVerticalSpeed = -2f;

        CharacterController characterController;
        FirstPersonLook look;
        Quaternion startBodyRotation;
        Quaternion startHeadRotation;
        float verticalSpeed;

        void Awake()
        {
            characterController = GetComponent<CharacterController>();
            look = new FirstPersonLook(lookSensitivity, maxPitch);
            startBodyRotation = transform.rotation;
            startHeadRotation = head.localRotation;
        }

        void OnEnable()
        {
            moveAction.action.Enable();
            lookAction.action.Enable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Update()
        {
            Look();
            Walk();
        }

        void Look()
        {
            // Mouse delta is already "pixels moved this frame": scaling it by deltaTime would make it jitter.
            look.Apply(lookAction.action.ReadValue<Vector2>());
            transform.rotation = startBodyRotation * look.BodyRotation;
            head.localRotation = startHeadRotation * look.HeadRotation;
        }

        void Walk()
        {
            var input = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
            var horizontal = (transform.forward * input.y + transform.right * input.x) * walkSpeed;

            if (characterController.isGrounded && verticalSpeed < 0f)
                verticalSpeed = GroundedVerticalSpeed;
            verticalSpeed += gravity * Time.deltaTime;

            characterController.Move((horizontal + Vector3.up * verticalSpeed) * Time.deltaTime);
        }
    }
}
