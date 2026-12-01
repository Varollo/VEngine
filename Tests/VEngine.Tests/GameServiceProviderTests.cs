namespace VEngine.Tests
{
    public class GameServiceProviderTests
    {
        private class TestGameService { }

        [Fact]
        public void TestRegisterServiceAndGetIt()
        {
            var provider = new GameServiceProvider();

            provider.Register(new TestGameService());
            Assert.NotNull(provider.Get<TestGameService>());
        }

        [Fact]
        public void TestRegisterSameServiceTwiceShouldThrow()
        {
            var provider = new GameServiceProvider();

            provider.Register(new TestGameService());
            Assert.Throws<InvalidOperationException>(
                () => provider.Register(new TestGameService()));
        }

        [Fact]
        public void TestGetUnregisteredServiceShouldThrow()
        {
            var provider = new GameServiceProvider();

            Assert.Throws<KeyNotFoundException>(
                () => provider.Get<TestGameService>());
        }
    }
}