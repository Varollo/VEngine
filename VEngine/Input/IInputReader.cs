namespace VEngine.Input
{
    public interface IInputReader
    {
        bool IsCommandPressed(InputCommand command);
        bool AreKeysPressed(params Key[] keys);
        bool AreMouseButtonsPressed(MouseButtons mouseButtons);
    }
}