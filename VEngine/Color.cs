namespace VEngine
{
    public record struct Color(int R, int G, int B, float A)
    {
        public static Color Black => new(0, 0, 0, 1.0f);
        public static Color White => new(255, 255, 255, 1.0f);
    }
}