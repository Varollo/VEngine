namespace VEngine.Audio
{
  public interface IAudioTrack
  {
    string Name { get; }
    float Volume { get; }
    float Pitch { get; }
    float Pan { get; }

    void Play(IAudio sound, float volume = 1f, float pitch = 0f, float pan = 0f);
    void Stop();
  }
}