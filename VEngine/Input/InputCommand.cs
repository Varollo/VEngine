namespace VEngine.Input
{
    public readonly record struct InputCommand (MouseButtons MouseButtons, params Key[] Keys);
}