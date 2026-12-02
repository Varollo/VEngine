namespace VEngine.Tests
{
    public class GameSceneTests
    {
        private class TestGameScene : GameScene
        {
            public bool Initialized { get; private set; }
            public bool Loaded { get; private set; }
            public bool Unloaded { get; private set; }
            public bool Updated { get; private set; }
            public bool Drawn { get; private set; }

            protected override void OnInitialize() => Initialized = true;
            protected override void OnLoad(IResourceManager resources) => Loaded = true;
            protected override void OnUnload(IResourceManager resources) => Unloaded = true;
            protected override void OnUpdate(ITimeManager time) => Updated = true;
            protected override void OnDraw(IDrawManager drawer) => Drawn = true;
        }
        private class TestGameScene2 : GameScene
        {
            public GameScene Child { get; private set; }

            protected override void OnInitialize() => AddChild(Child = new GameScene());
            protected override void OnUpdate(ITimeManager time) => RemoveChild(Child);
        }

        [Fact]
        public void TestAddChildToInitializedParentInitializesChild()
        {
            var parent = new GameScene();
            var child = new TestGameScene();

            parent.Initialize();
            Assert.False(child.Initialized);

            parent.AddChild(child);
            Assert.True(child.Initialized);
        }

        [Fact]
        public void TestAddChildToTree()
        {
            var parent = new GameScene();
            var child = new GameScene();

            var gameManager = new GameManager();
            gameManager.Initialize(parent, null);

            Assert.False(child.InTree);
            parent.AddChild(child);
            Assert.True(child.InTree);
        }

        [Fact]
        public void TestRootShouldBeInTree()
        {
            var root = new GameScene();

            Assert.False(root.InTree);

            var gameManager = new GameManager();
            gameManager.Initialize(root, null);

            Assert.True(root.InTree);
        }

        [Fact]
        public void TestRemoveChildFromTree()
        {
            var parent = new GameScene();
            var child = new GameScene();

            var gameManager = new GameManager();
            gameManager.Initialize(parent, null);

            parent.AddChild(child);
            parent.Initialize();

            Assert.True(child.InTree);
            parent.RemoveChild(child);
            Assert.False(child.InTree);
        }

        [Fact]
        public void TestRemoveChildDuringUpdate()
        {
            var scene = new TestGameScene2();

            var gameManager = new GameManager();
            gameManager.Initialize(scene, null);

            Assert.True(scene.Child.InTree);

            scene.UpdateScene(null);

            Assert.False(scene.Child.InTree);
        }

        [Fact]
        public void TestRemoveParentRemovesChildFromTree()
        {
            var root = new GameScene();
            var parent = new GameScene();
            var child = new GameScene();

            root.AddChild(parent);
            parent.AddChild(child);

            var gameManager = new GameManager();
            gameManager.Initialize(root, null);

            Assert.True(child.InTree);
            root.RemoveChild(parent);
            Assert.False(child.InTree);
        }

        [Fact]
        public void TestRemoveChildFromNotParentShouldThrow()
        {
            var parent = new GameScene();
            var child = new GameScene();

            Assert.Throws<InvalidOperationException>(
                () => parent.RemoveChild(child));
        }

        [Fact]
        public void TestUpdateInactiveScene()
        {
            var scene = new TestGameScene
            {
                IsActive = false
            };

            Assert.False(scene.Updated);
            scene.UpdateScene(null);
            Assert.False(scene.Updated);
        }

        [Fact]
        public void TestDrawInvisibleScene()
        {
            var scene = new TestGameScene
            {
                IsVisible = false
            };

            Assert.False(scene.Drawn);
            scene.DrawScene(null);
            Assert.False(scene.Drawn);
        }

        [Fact]
        public void TestHookCallsOnChildren()
        {
            var parent = new GameScene();
            var child = new TestGameScene();
            parent.AddChild(child);

            Assert.False(child.Initialized);
            parent.Initialize();
            Assert.True(child.Initialized);

            Assert.False(child.Loaded);
            parent.LoadScene(null);
            Assert.True(child.Loaded);

            Assert.False(child.Unloaded);
            parent.UnloadScene(null);
            Assert.True(child.Unloaded);

            Assert.False(child.Updated);
            parent.UpdateScene(null);
            Assert.True(child.Updated);

            Assert.False(child.Drawn);
            parent.DrawScene(null);
            Assert.True(child.Drawn);
        }
    }
}