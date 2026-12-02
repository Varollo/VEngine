namespace VEngine.Tests
{
    public class VectorTests
    {
        [Fact]
        public void TestFloorCeilingRound()
        {
            Assert.Equal(Vector.Zero, Vector.Floor(new(0.9f, 0.8f)));
            Assert.Equal(Vector.One, Vector.Ceiling(new(0.1f, 0.2f)));
            Assert.Equal(Vector.Down, Vector.Round(new(0.2f, 0.6f)));
        }

        [Fact]
        public void TestClamp()
        {
            Assert.Equal(new Vector(0.0f, 1.0f), Vector.Clamp(new(-10.0f, 20.0f), Vector.Zero, Vector.One));
        }

        [Fact]
        public void TestDistance()
        {
            Assert.Equal(1.0f, Vector.Distance(Vector.Zero, Vector.Up));
            Assert.Equal(1.0f, Vector.SqrdDistance(Vector.Zero, Vector.Up));
        }

        [Fact]
        public void TestLength()
        {
            Assert.Equal(1.0f, Vector.Right.Length());
            Assert.Equal(1.0f, Vector.Right.SqrdLength());
        }

        [Fact]
        public void TestDot()
        {
            Assert.Equal(2.0f, Vector.Dot(Vector.One, Vector.One));
        }

        [Fact]
        public void TestNormalize()
        {
            Assert.Equal(new Vector(1.0f, 0.0f), Vector.Normalize(new (2.0f, 0.0f)));
        }

        [Fact]
        public void TestLerp()
        {
            Assert.Equal(new Vector(0.5f, 0.5f), Vector.Lerp(Vector.Zero, Vector.One, 0.5f));
            Assert.Equal(Vector.One, Vector.Lerp(Vector.Zero, Vector.One, 4.0f));
            Assert.Equal(Vector.Zero, Vector.Lerp(Vector.Zero, Vector.One, -4.0f));
        }
    }
}