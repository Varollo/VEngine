namespace VEngine
{
  public interface IGameContext
    {
        IDrawManager DrawManager { get; }
        IResourceManager ResourceManager { get; }
        ITimeManager TimeManager { get; }
    }
}