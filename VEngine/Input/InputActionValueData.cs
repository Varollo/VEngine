namespace VEngine.Input
{
    public readonly record struct InputActionValueData<TValue>(string Name, TValue Value) : IInputData { }
}