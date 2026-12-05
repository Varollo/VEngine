using VEngine.Audio;
using VEngine.Input;

namespace VEngine
{
  public record GameContext(ITimeManager Time, InputManager Input, AudioManager Audio) { }
}