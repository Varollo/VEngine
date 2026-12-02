namespace VEngine.Tests
{
    public class RectangleTests
    {
        [Fact]
        public void TestContainsPoint()
        {
            var rect = new Rectangle(-1, -1, 2, 2);
            var point = new Vector(0.5f, -0.5f);
            Assert.True(rect.Contains(point));
        }

        [Fact]
        public void TestIntersectsRectangle()
        {
            var rect1 = new Rectangle(-1, -1, 1, 1);
            var rect2 = new Rectangle(-2, -2, 2, 2);
            Assert.True(rect1.Intersects(rect2));
            Assert.True(rect2.Intersects(rect1));
        }
    }
}