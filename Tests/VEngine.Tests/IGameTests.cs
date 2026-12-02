namespace VEngine.Tests
{
    public class IGameTests
    {
        private class TestGame : IGame
        {
            public bool Running { get; private set; }

            public void Run() => Running = true;
            public void Exit() => Running = false;

            public void Dispose()
            {
                Exit();
            }
        }

        [Fact]
        public void TestRunStartsGameAndExitStopsIt()
        {
            var game = new TestGame();
            Assert.False(game.Running);

            game.Run();
            Assert.True(game.Running);

            game.Exit();
            Assert.False(game.Running);
        }
    }
}