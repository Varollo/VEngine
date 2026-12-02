namespace VEngine
{
    public record struct Vector(float X, float Y)
    {
        public static Vector Zero => new(0.0f, 0.0f);
        public static Vector One => new(1.0f, 1.0f);
        public static Vector Up => new(0.0f, -1.0f);
        public static Vector Down => new(0.0f, 1.0f);
        public static Vector Left => new(-1.0f, 0.0f);
        public static Vector Right => new(1.0f, 0.0f);

        public static Vector Floor(Vector vector)
        {
            return new(MathF.Floor(vector.X), MathF.Floor(vector.Y));
        }

        public static Vector Ceiling(Vector vector)
        {
            return new(MathF.Ceiling(vector.X), MathF.Ceiling(vector.Y));
        }

        public static Vector Round(Vector vector)
        {
            return new(MathF.Round(vector.X), MathF.Round(vector.Y));
        }

        public static Vector Clamp(Vector vector, Vector min, Vector max)
        {
            if (vector.X > max.X) vector.X = max.X;
            else if (vector.X < min.X) vector.X = min.X;

            if (vector.Y > max.Y) vector.Y = max.Y;
            else if (vector.Y < min.Y) vector.Y = min.Y;

            return vector;
        }

        public static float SqrdDistance(Vector a, Vector b)
        {
            var tempX = a.X - b.X;
            var tempY = a.Y - b.Y;
            return tempX * tempX + tempY * tempY;
        }

        public static float Distance(Vector a, Vector b)
        {
            return MathF.Sqrt(SqrdDistance(a, b));
        }

        public readonly float SqrdLength()
        {
            return X * X + Y * Y;
        }

        public readonly float Length()
        {
            return MathF.Sqrt(SqrdLength());
        }

        public static float Dot(Vector a, Vector b)
        {
            return a.X * b.X + a.Y * b.Y;
        }

        public static Vector Normalize(Vector vector)
        {
            return vector / vector.Length();
        }

        public static Vector Lerp(Vector from, Vector to, float value)
        {
            if (value > 1.0f) value = 1.0f;
            else if (value < 0.0f) value = 0.0f;

            var x = from.X + value * (to.X - from.X);
            var y = from.Y + value * (to.Y - from.Y);
            
            return new(x, y);
        }

        public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
        public static Vector operator -(Vector a, Vector b) => new(a.X - b.X, a.Y - b.Y);
        public static Vector operator *(Vector a, Vector b) => new(a.X * b.X, a.Y * b.Y);
        public static Vector operator /(Vector a, Vector b) => new(a.X / b.X, a.Y / b.Y);
        public static Vector operator +(Vector a, float b) => new(a.X + b, a.Y + b);
        public static Vector operator -(Vector a, float b) => new(a.X - b, a.Y - b);
        public static Vector operator *(Vector a, float b) => new(a.X * b, a.Y * b);
        public static Vector operator /(Vector a, float b) => new(a.X / b, a.Y / b);
    }
}