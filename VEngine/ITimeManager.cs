namespace VEngine
{
    public interface ITimeManager
    {
        DateTime Time { get; }
        TimeSpan Runtime { get; }
        float DeltaTime { get; }
    }
}