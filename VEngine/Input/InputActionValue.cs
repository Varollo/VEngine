namespace VEngine.Input
{
    public abstract class InputActionValue<TValue>(string name) : IInputAction
    {
        public event Action<IInputData>? Triggered;

        public TValue Value { get; private set; }
        public string Name => name;

        public void ReadInput(IInputReader reader)
        {
            if (IsTriggered(reader))
            {
                Value = ReadValue();
                Triggered?.Invoke(new InputActionValueData<TValue>(Name, Value));
            }
        }

        protected virtual void OnTriggered() { }

        protected abstract bool IsTriggered(IInputReader reader);
        protected abstract TValue ReadValue();
    }
}