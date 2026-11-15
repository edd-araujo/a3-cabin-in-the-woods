using UnityEngine;

namespace CabinInTheWoods.Player
{
    /// <summary>
    /// Turns mouse movement into where a first-person player is looking.
    /// </summary>
    public class FirstPersonLook
    {
        readonly float sensitivity;
        readonly float maxPitch;
        float yaw;
        float pitch;

        /// <param name="sensitivity">Degrees turned per pixel of mouse movement.</param>
        /// <param name="maxPitch">How far, in degrees, the head can tilt up or down.</param>
        public FirstPersonLook(float sensitivity, float maxPitch)
        {
            this.sensitivity = sensitivity;
            this.maxPitch = maxPitch;
        }

        /// <summary>Turn of the whole body around the vertical axis.</summary>
        public Quaternion BodyRotation => Quaternion.Euler(0f, yaw, 0f);

        /// <summary>Tilt of the head (camera) up or down, relative to the body.</summary>
        public Quaternion HeadRotation => Quaternion.Euler(-pitch, 0f, 0f);

        /// <param name="mouseDelta">Mouse movement this frame, in pixels.</param>
        public void Apply(Vector2 mouseDelta)
        {
            yaw += mouseDelta.x * sensitivity;
            pitch = Mathf.Clamp(pitch + mouseDelta.y * sensitivity, -maxPitch, maxPitch);
        }
    }
}
