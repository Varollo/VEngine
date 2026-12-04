namespace VEngine.Input
{
    public class InputActionVector(string name, InputCommand positiveX, InputCommand negativeX, InputCommand positiveY, InputCommand negativeY) : InputActionValue<Vector>(name)
    {
        private float _directonX;
        private float _directonY;

        protected override bool IsTriggered(IInputReader reader)
        {
            if (reader.IsCommandPressed(positiveX))
                _directonX = 1.0f;
            else if (reader.IsCommandPressed(negativeX))
                _directonX = -1.0f;
            else
                _directonX = 0.0f;

            if (reader.IsCommandPressed(positiveY))
                _directonY = 1.0f;
            else if (reader.IsCommandPressed(negativeY))
                _directonY = -1.0f;
            else
                _directonY = 0.0f;

            return _directonX != 0.0f || _directonY != 0.0f;
        }

        protected override Vector ReadValue()
        {
            return new(_directonX, _directonY);
        }
    }
}