using UnityEngine;

namespace CabinInTheWoods.Music
{
    /// <summary>
    /// Calm background music: now and then a track picked at random plays once, followed by a long silence that
    /// leaves the forest's sounds in front.
    /// A single player carries on from the start menu into the game and back: one that finds the music already
    /// playing when its scene loads removes itself. The music keeps playing in the pause menu.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour
    {
        [SerializeField] AudioClip[] tracks;
        [Tooltip("Seconds of silence when the game starts, before the first track.")]
        [SerializeField] float firstTrackDelay = 8f;
        [Tooltip("Shortest silence between two tracks, in seconds.")]
        [SerializeField] float minSilence = 60f;
        [Tooltip("Longest silence between two tracks, in seconds.")]
        [SerializeField] float maxSilence = 180f;

        static MusicPlayer current;

        AudioSource source;
        MusicShuffle shuffle;
        float silenceLeft;

        void Awake()
        {
            if (current != null)
            {
                enabled = false; // destroyed only at the end of the frame
                Destroy(gameObject);
                return;
            }
            current = this;
            DontDestroyOnLoad(gameObject);

            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            // The pause menu pauses every sound (AudioListener.pause); the music goes on over it.
            // Only settable from code.
            source.ignoreListenerPause = true;

            shuffle = new MusicShuffle(tracks.Length, minSilence, maxSilence, new System.Random());
            silenceLeft = firstTrackDelay;
        }

        void OnDestroy()
        {
            if (current == this)
                current = null;
        }

        void Update()
        {
            if (source.isPlaying)
                return;
            // Unscaled: the pause menu stops game time, but the silence still counts down.
            silenceLeft -= Time.unscaledDeltaTime;
            if (silenceLeft > 0f)
                return;
            source.clip = tracks[shuffle.NextTrack()];
            source.Play();
            silenceLeft = shuffle.NextSilence(); // counts down once the track is over
        }
    }
}
