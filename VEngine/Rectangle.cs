namespace VEngine
{
    public record struct Rectangle(int X, int Y, int Width, int Height)
    {
        public readonly int Left => X;
        public readonly int Right => X + Width;
        public readonly int Top => Y;
        public readonly int Bottom => Y + Height;
        public readonly Vector Center => new(X + Width / 2f, Y + Height / 2f);
        public readonly bool IsEmpty => Width <= 0 || Height <= 0;

        public readonly bool Contains(Vector point)
        {
            return point.X >= Left && point.X < Right
                && point.Y >= Top && point.Y < Bottom;
        }

        public readonly bool Intersects(Rectangle other)
        {
            return other.Left < Right
                && Left < other.Right
                && other.Top < Bottom
                && Top < other.Bottom;
        }

        public static Rectangle Empty => new();
    }
}