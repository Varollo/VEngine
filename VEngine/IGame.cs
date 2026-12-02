namespace VEngine
{
    /// <summary>
    /// Represents the entry point of the application.
    /// Implemented once per game by the game's own class.
    /// </summary>
    public interface IGame : IDisposable
    {
        /// <summary>
        /// Starts the game.
        /// </summary>
        void Run();

        /// <summary>
        /// Requests the end of the game.
        /// </summary>
        void Exit();
    }
}