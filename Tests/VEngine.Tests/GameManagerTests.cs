namespace VEngine.Tests
{
    public class GameManagerTests
    {
        [Fact]
        public void TestGameManagerStartsRunningOnInitialize()
        {
            var gameManager = new GameManager(new());

            Assert.False(gameManager.Initialized);
            gameManager.Initialize(new());
            Assert.True(gameManager.Initialized);
        }

        [Fact]
        public void TestInitializeGameManagerTwiceThrows()
        {
            var gameManager = new GameManager(new GameScene());

            gameManager.Initialize(new());
            
            Assert.Throws<InvalidOperationException>(
                () => gameManager.Initialize(new()));
        }
    }
}