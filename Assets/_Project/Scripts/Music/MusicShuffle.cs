namespace CabinInTheWoods.Music
{
    /// <summary>
    /// Picks the background music's next track at random, never the one that just played,
    /// and how long the silence after it lasts.
    /// </summary>
    public class MusicShuffle
    {
        readonly int trackCount;
        readonly float minSilence;
        readonly float maxSilence;
        readonly System.Random random;
        int previous = -1;

        /// <param name="minSilence">Shortest silence between two tracks, in seconds.</param>
        /// <param name="maxSilence">Longest silence between two tracks, in seconds.</param>
        public MusicShuffle(int trackCount, float minSilence, float maxSilence, System.Random random)
        {
            this.trackCount = trackCount;
            this.minSilence = minSilence;
            this.maxSilence = maxSilence;
            this.random = random;
        }

        /// <summary>Seconds of silence before the next track, between the limits.</summary>
        public float NextSilence()
        {
            return minSilence + (float)random.NextDouble() * (maxSilence - minSilence);
        }

        /// <summary>Index of the track to play next.</summary>
        public int NextTrack()
        {
            if (previous < 0 || trackCount == 1) // with a single track, it can only repeat
                previous = random.Next(trackCount);
            else
            {
                // Draw among the other tracks only: shift past the previous one.
                var next = random.Next(trackCount - 1);
                previous = next >= previous ? next + 1 : next;
            }
            return previous;
        }
    }
}
