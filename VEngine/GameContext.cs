namespace VEngine
{
    public class GameContext(
        IDrawManager drawManager,
        IResourceManager resourceManager,
        ITimeManager timeManager) : IGameContext
    {
        public IDrawManager DrawManager => drawManager;
        public IResourceManager ResourceManager => resourceManager;
        public ITimeManager TimeManager => timeManager;
    }
}