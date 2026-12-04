namespace VEngine.Input
{
    public class InputActionAxis(string name, InputCommand positive, InputCommand negative) : InputActionValue<float>(name)
    {
        private float _directon;

        protected override bool IsTriggered(IInputReader reader)
        {
            if (reader.IsCommandPressed(positive))
            {
                _directon = 1.0f;
            }
            else if (reader.IsCommandPressed(negative))
            {
                _directon = -1.0f;
            }
            else
            {
                _directon = 0.0f;
                return false;
            }

            return true;
        }

        protected override float ReadValue()
        {
            return _directon;
        }
    }
}