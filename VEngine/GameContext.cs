using VEngine.Input;

namespace VEngine
{
  public record GameContext(ITimeManager Time, InputManager Input) { }
}