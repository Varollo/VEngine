using VEngine.Input;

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
            public TResource Load<TResource>(string resourceName) where TResource : IResource => (TResource)new object();
        }
        private class TestTimeManager : ITimeManager
        {
            public DateTime Time => default;
            public TimeSpan Runtime => default;
            public float DeltaTime => 0.0f;
        }
        private class TestInputReader : IInputReader
        {
            public bool IsCommandPressed(InputCommand command)
            {
                throw new NotImplementedException();
            }
            
            public bool AreKeysPressed(params Key[] keys)
            {
                throw new NotImplementedException();
            }

            public bool AreMouseButtonsPressed(MouseButtons mouseButtons)
            {
                throw new NotImplementedException();
            }
        }
        private class TestGameScene : GameScene
        {
            public bool HasLoaded;
            public bool HasUnloaded;
            public bool HasUpdated;
            public bool HasDrawn;

            protected override void OnLoad(IResourceManager resources) => HasLoaded = true;
            protected override void OnUnload(IResourceManager resources) => HasUnloaded = true;
            protected override void OnUpdate() => HasUpdated = true;
            protected override void OnDraw(IDrawManager drawer) => HasDrawn = true;

        }

        [Fact]
        public void TestGameManagerStartsRunningOnInitialize()
        {
            var gameManager = new GameManager(new TestResourcemanager(), new TestDrawManager(), new TestTimeManager(), new TestInputReader());

            Assert.False(gameManager.Initialized);
            gameManager.Initialize(new());
            Assert.True(gameManager.Initialized);
        }

        [Fact]
        public void TestInitializeGameManagerTwiceThrows()
        {
            var gameManager = new GameManager(new TestResourcemanager(), new TestDrawManager(), new TestTimeManager(), new TestInputReader());

            gameManager.Initialize(new());

            Assert.Throws<InvalidOperationException>(
                () => gameManager.Initialize(new()));
        }

        [Fact]
        public void TestCallMethodBeforeInitializeShouldThrow()
        {
            var gameManager = new GameManager(new TestResourcemanager(), new TestDrawManager(), new TestTimeManager(), new TestInputReader());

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
            var gameManager = new GameManager(new TestResourcemanager(), new TestDrawManager(), new TestTimeManager(), new TestInputReader());
            var gameScene = new TestGameScene();

            gameManager.Initialize(gameScene);
            Assert.False(gameScene.HasLoaded);

            gameManager.Load();
            Assert.True(gameScene.HasLoaded);
        }

        [Fact]
        public void TestGameManagerUnloadShouldUnloadRootScene()
        {
            var gameManager = new GameManager(new TestResourcemanager(), new TestDrawManager(), new TestTimeManager(), new TestInputReader());
            var gameScene = new TestGameScene();

            gameManager.Initialize(gameScene);
            Assert.False(gameScene.HasUnloaded);

            gameManager.Unload();
            Assert.True(gameScene.HasUnloaded);
        }

        [Fact]
        public void TestGameManagerUpdateShouldUpdateRootScene()
        {
            var gameManager = new GameManager(new TestResourcemanager(), new TestDrawManager(), new TestTimeManager(), new TestInputReader());
            var gameScene = new TestGameScene();

            gameManager.Initialize(gameScene);
            Assert.False(gameScene.HasUpdated);

            gameManager.Update();
            Assert.True(gameScene.HasUpdated);
        }

        [Fact]
        public void TestGameManagerDrawShouldDrawRootScene()
        {
            var gameManager = new GameManager(new TestResourcemanager(), new TestDrawManager(), new TestTimeManager(), new TestInputReader());
            var gameScene = new TestGameScene();

            gameManager.Initialize(gameScene);
            Assert.False(gameScene.HasDrawn);

            gameManager.Draw();
            Assert.True(gameScene.HasDrawn);
        }
    }
}