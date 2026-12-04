namespace VEngine.Input
{
    public class InputActionButton(string name, InputCommand command) : IInputAction
    {
        public event Action<IInputData>? Triggered;

        public InputCommand Command { get; private set; } = command;
        public string Name => name;

        public void ReadInput(IInputReader reader)
        {
            if (reader.IsCommandPressed(Command))
            {
                OnTriggered();
                Triggered?.Invoke(GetData());
            }
        }

        public void SetCommand(InputCommand command)
        {
            Command = command;
        }

        protected virtual IInputData GetData()
        {
            return new InputActionButtonData(Name);
        }

        protected virtual void OnTriggered() { }
    }
}