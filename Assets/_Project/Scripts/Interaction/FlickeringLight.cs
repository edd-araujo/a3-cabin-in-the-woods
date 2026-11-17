using UnityEngine;

namespace CabinInTheWoods.Interaction
{
    /// <summary>
    /// Makes a light's intensity waver gently around the value set in the scene, like a flame.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class FlickeringLight : MonoBehaviour
    {
        [Tooltip("How far the intensity strays from its scene value, as a fraction of it (0.15 = ±15%).")]
        [SerializeField, Range(0f, 1f)] float amount = 0.15f;
        [Tooltip("How fast the intensity changes. Higher is more nervous.")]
        [SerializeField] float speed = 6f;

        Light flame;
        float baseIntensity;
        float noiseOffset;

        void Awake()
        {
            flame = GetComponent<Light>();
            baseIntensity = flame.intensity;
            noiseOffset = Random.value * 100f; // so two flames never flicker in step
        }

        void Update()
        {
            var noise = Mathf.PerlinNoise(Time.time * speed, noiseOffset) * 2f - 1f; // about -1..1
            flame.intensity = baseIntensity * (1f + amount * noise);
        }
    }
}
