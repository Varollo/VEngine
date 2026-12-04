namespace VEngine.Input
{
  public interface IInputAction
  {
    event Action<IInputData>? Triggered;

    string Name { get; }

    void ReadInput(IInputReader reader);
  }
}