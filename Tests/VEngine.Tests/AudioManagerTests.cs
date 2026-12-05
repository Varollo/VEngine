using VEngine.Audio;

namespace VEngine.Tests
{
    public class AudioManagerTests
    {
        private class TestAudioTrack(string name) : IAudioTrack
        {
            public string Name => name;
            public float Volume => 1.0f;
            public float Pitch => 0.0f;
            public float Pan => 0.0f;
         
            public bool Playing { get; private set; }
            public int PlayedTimes { get; private set; }

            public void Play(IAudio sound, float volume = 1, float pitch = 0, float pan = 0)
            {
                Playing = true;
                PlayedTimes++;
            }

            public void Stop()
            {
                Playing = false;
            }
        }

        [Fact]
        public void TestSetAudioTrackShouldOverrideOldTrack()
        {
            const string AudioTrackName = "test_track";
            var audioManager = new AudioManager();

            var track1 = new TestAudioTrack(AudioTrackName);
            var track2 = new TestAudioTrack(AudioTrackName);

            audioManager.SetTrack(track1);
            
            audioManager.Play(AudioTrackName, null);
            audioManager.Play(AudioTrackName, null);
            Assert.Equal(2, track1.PlayedTimes);

            audioManager.SetTrack(track2);

            audioManager.Play(AudioTrackName, null);
            Assert.Equal(1, track2.PlayedTimes);
        }

        [Fact]
        public void TestPlayStopAudioTrack()
        {
            const string AudioTrackName = "test_track";
            var track = new TestAudioTrack(AudioTrackName);
            var audioManager = new AudioManager(track);

            Assert.False(track.Playing);
            
            audioManager.Play(AudioTrackName, null);
            Assert.True(track.Playing);

            audioManager.Stop(AudioTrackName);
            Assert.False(track.Playing);
        }
    }
}