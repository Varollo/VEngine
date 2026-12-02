namespace VEngine
{
    public interface IDrawManager
    {
        void BeginDraw();
        void Draw(ITexture texture, Vector position, Color color);
        void Draw(ITexture texture, Vector position, Rectangle sourceRectangle, Color color);
        void Draw(ITexture texture, Vector position, Rectangle sourceRectangle, Color color, float rotation, Vector origin, Vector scale);
        void EndDraw();
    }
}