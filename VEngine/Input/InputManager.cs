namespace VEngine.Input
{
    public class InputManager(IInputReader reader)
    {
        private readonly Dictionary<string, IInputAction> _actions = [];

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