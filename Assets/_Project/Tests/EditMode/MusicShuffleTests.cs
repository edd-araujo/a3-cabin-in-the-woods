using CabinInTheWoods.Music;
using NUnit.Framework;

namespace CabinInTheWoods.Tests
{
    public class MusicShuffleTests
    {
        [Test]
        public void WithTwoTracks_TheyTakeTurns()
        {
            var music = new MusicShuffle(trackCount: 2, minSilence: 60f, maxSilence: 180f, new System.Random(1));

            var first = music.NextTrack();
            var other = 1 - first;

            Assert.That(new[] { music.NextTrack(), music.NextTrack(), music.NextTrack(), music.NextTrack() },
                Is.EqualTo(new[] { other, first, other, first }));
        }

        [Test]
        public void WithASingleTrack_ItPlaysThatTrackEveryTime()
        {
            var music = new MusicShuffle(trackCount: 1, minSilence: 60f, maxSilence: 180f, new System.Random(4));

            Assert.That(new[] { music.NextTrack(), music.NextTrack(), music.NextTrack() },
                Is.EqualTo(new[] { 0, 0, 0 }));
        }

        [Test]
        public void TheNextTrack_IsNeverTheOneThatJustPlayed_AndEveryTrackGetsItsTurn()
        {
            var music = new MusicShuffle(trackCount: 4, minSilence: 60f, maxSilence: 180f, new System.Random(2));
            var timesPlayed = new int[4];

            var previous = music.NextTrack();
            for (var i = 0; i < 400; i++)
            {
                var next = music.NextTrack();
                Assert.That(next, Is.Not.EqualTo(previous), $"track {next} twice in a row");
                timesPlayed[next]++;
                previous = next;
            }

            // About 100 each; far fewer would mean some track is being left out.
            Assert.That(timesPlayed, Has.All.GreaterThan(50));
        }

        [Test]
        public void TheSilenceBetweenTracks_StaysWithinItsLimits_AndVaries()
        {
            var music = new MusicShuffle(trackCount: 3, minSilence: 60f, maxSilence: 180f, new System.Random(3));
            var silences = new float[200];

            for (var i = 0; i < silences.Length; i++)
                silences[i] = music.NextSilence();

            Assert.That(silences, Has.All.InRange(60f, 180f));
            Assert.That(silences, Has.Some.LessThan(90f), "short silences");
            Assert.That(silences, Has.Some.GreaterThan(150f), "long silences");
        }
    }
}
