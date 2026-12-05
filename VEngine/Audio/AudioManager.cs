namespace VEngine.Audio
{
    public class AudioManager
    {
        private readonly Dictionary<string, IAudioTrack> _tracks = [];

        public AudioManager(params IAudioTrack[] audioTracks) : this((IEnumerable<IAudioTrack>)audioTracks) { }
        public AudioManager(IEnumerable<IAudioTrack> audioTracks)
        {
            if (audioTracks != null)
                foreach (var track in audioTracks)
                    SetTrack(track);
        }

        public void SetTrack(IAudioTrack track)
        {
            if (!_tracks.TryAdd(track.Name, track))
                _tracks[track.Name] = track;
        }

        public void Play(string trackName, IAudio audio, float volume = 1.0f, float pitch = 0.0f, float pan = 0.0f)
        {
            _tracks[trackName].Play(audio, volume, pitch, pan);
        }

        public void Stop(string trackName)
        {
            _tracks[trackName].Stop();
        }
    }
}