namespace VEngine.Input
{
    public class InputManager(IInputReader reader)
    {
        private readonly Dictionary<string, IInputAction> _actions = [];

        public InputManager(IInputReader reader, params IInputAction[] inputActions) : this(reader, (IEnumerable<IInputAction>)inputActions) { }
        public InputManager(IInputReader reader, IEnumerable<IInputAction> inputActions) : this(reader)
        {
            if (inputActions != null)
                foreach (var action in inputActions)
                    AddAction(action);
        }

        public IInputReader Reader { get; } = reader;

        public void AddAction(IInputAction action)
        {
            _actions.Add(action.Name, action);
        }

        public IInputAction GetAction(string name)
        {
            return _actions[name];
        }

        public void ReadInput()
        {
            foreach (var action in _actions.Values)
                action.ReadInput(Reader);
        }
    }
}