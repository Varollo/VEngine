namespace VEngine.Tests
{
    public class GameManagerTests
    {
        private class TestDrawManager : IDrawManager
        {
            public void BeginDraw() { }
            public void Draw(ITexture texture, Vector position, Color color) { }
            public void Draw(ITexture texture, Vector position, Rectangle sourceRectangle, Color color) { }
            public void Draw(ITexture texture, Vector position, Rectangle sourceRectangle, Color color, float rotation, Vector origin, Vector scale) { }
            public void EndDraw() { }
        }
        private class TestResourcemanager : IResourceManager
        {
            public TResource Load<TResource>(string resourceName) where TResource : IResource => (TResource)new Object();
        }
        private class TestTimeManager : ITimeManager
        {
            public DateTime Time => default;
            public TimeSpan Runtime => default;
            public float DeltaTime => 0.0f;
        }
        private class TestGameContext : IGameContext
        {
            public IDrawManager DrawManager => new TestDrawManager();

            public IResourceManager ResourceManager => new TestResourcemanager();

            public ITimeManager TimeManager => new TestTimeManager();
        }
        private class TestGameScene : GameScene
        {
            public bool HasLoaded;
            public bool HasUnloaded;
            public bool HasUpdated;
            public bool HasDrawn;

            protected override void OnLoad(IResourceManager resources) => HasLoaded = true;
            protected override void OnUnload(IResourceManager resources) => HasUnloaded = true;
            protected override void OnUpdate(ITimeManager time) => HasUpdated = true;
            protected override void OnDraw(IDrawManager drawer) => HasDrawn = true;

        }

        [Fact]
        public void TestGameManagerStartsRunningOnInitialize()
        {
            var gameManager = new GameManager();
            var gameContext = new TestGameContext();

            Assert.False(gameManager.Initialized);
            gameManager.Initialize(new(), gameContext);
            Assert.True(gameManager.Initialized);
        }

        [Fact]
        public void TestInitializeGameManagerTwiceThrows()
        {
            var gameManager = new GameManager();
            var gameContext = new TestGameContext();

            gameManager.Initialize(new(), gameContext);

            Assert.Throws<InvalidOperationException>(
                () => gameManager.Initialize(new(), gameContext));
        }

        [Fact]
        public void TestCallMethodBeforeInitializeShouldThrow()
        {
            var gameManager = new GameManager();

            Assert.Throws<InvalidOperationException>(
                () => gameManager.Load());
            
            Assert.Throws<InvalidOperationException>(
                () => gameManager.Unload());
            
            Assert.Throws<InvalidOperationException>(
                () => gameManager.Update());
            
            Assert.Throws<InvalidOperationException>(
                () => gameManager.Draw());
        }

        [Fact]
        public void TestGameManagerLoadShouldLoadRootScene()
        {
            var gameManager = new GameManager();
            var gameContext = new TestGameContext();
            var gameScene = new TestGameScene();

            gameManager.Initialize(gameScene, gameContext);
            Assert.False(gameScene.HasLoaded);

            gameManager.Load();
            Assert.True(gameScene.HasLoaded);
        }
        
        [Fact]
        public void TestGameManagerUnloadShouldUnloadRootScene()
        {
            var gameManager = new GameManager();
            var gameContext = new TestGameContext();
            var gameScene = new TestGameScene();

            gameManager.Initialize(gameScene, gameContext);
            Assert.False(gameScene.HasUnloaded);

            gameManager.Unload();
            Assert.True(gameScene.HasUnloaded);
        }
        
        [Fact]
        public void TestGameManagerUpdateShouldUpdateRootScene()
        {
            var gameManager = new GameManager();
            var gameContext = new TestGameContext();
            var gameScene = new TestGameScene();

            gameManager.Initialize(gameScene, gameContext);
            Assert.False(gameScene.HasUpdated);

            gameManager.Update();
            Assert.True(gameScene.HasUpdated);
        }
        
        [Fact]
        public void TestGameManagerDrawShouldDrawRootScene()
        {
            var gameManager = new GameManager();
            var gameContext = new TestGameContext();
            var gameScene = new TestGameScene();

            gameManager.Initialize(gameScene, gameContext);
            Assert.False(gameScene.HasDrawn);

            gameManager.Draw();
            Assert.True(gameScene.HasDrawn);
        }
    }
}