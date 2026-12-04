using VEngine.Input;

namespace VEngine.Tests
{
    public class InputTests
    {
        private class TestInputReader : IInputReader
        {
            public bool IsCommandPressed(InputCommand command) => true;
            public bool AreKeysPressed(params Key[] keys) => true;
            public bool AreMouseButtonsPressed(MouseButtons mouseButtons) => true;
        }

        [Fact]
        public void TestAddActionGetAction()
        {
            const string ActionName = "test_action";
            var inputManager = new InputManager(new TestInputReader());

            Assert.Throws<KeyNotFoundException>(
                      () => inputManager.GetAction(ActionName));

            inputManager.AddAction(new InputActionButton(ActionName, new(MouseButtons.None, Key.A)));

            Assert.NotNull(inputManager.GetAction(ActionName));
        }

        [Fact]
        public void TestActionTriggers()
        {
            const string ActionName = "test_action";
            var inputManager = new InputManager(new TestInputReader());

            var triggered = false;
            void action(IInputData inputData) => triggered = true;

            InputActionButton inputAction = new(ActionName,
                command: new(MouseButtons.None, Key.A));

            inputManager.AddAction(inputAction);

            inputAction.Triggered += action;
            inputManager.ReadInput();

            Assert.True(triggered);
        }

        [Fact]
        public void TestChangeKeysOnInputAction()
        {
            const string ActionName = "test_action";
            var inputManager = new InputManager(new TestInputReader());

            var triggered = false;
            void action(IInputData inputData) => triggered = true;

            InputActionButton inputAction = new(ActionName,
                command: new(MouseButtons.None, Key.A));

            inputManager.AddAction(inputAction);

            inputAction.Triggered += action;
            inputManager.ReadInput();

            Assert.True(triggered);

            triggered = false;

            inputAction.SetCommand(new(MouseButtons.Left | MouseButtons.Right, Key.B));

            inputManager.ReadInput();

            Assert.True(triggered);
        }

        [Fact]
        public void TestInputActionAxis()
        {
            const string ActionName = "test_action";
            var inputManager = new InputManager(new TestInputReader());

            var value = 6.7f;
            void action(IInputData inputData) => value = ((InputActionValueData<float>)inputData).Value;

            InputActionAxis inputAction = new(ActionName,
                positive: new(MouseButtons.None, Key.A),
                negative: new(MouseButtons.None, Key.B));

            inputManager.AddAction(inputAction);

            inputAction.Triggered += action;
            inputManager.ReadInput();

            Assert.Equal(1.0f, value);
        }

        [Fact]
        public void TestInputActionVector()
        {
            const string ActionName = "test_action";
            var inputManager = new InputManager(new TestInputReader());

            var value = new Vector(6.0f, 7.0f);
            void action(IInputData inputData) => value = ((InputActionValueData<Vector>)inputData).Value;

            InputActionVector inputAction = new(ActionName,
                positiveX: new(MouseButtons.None, Key.A),
                negativeX: new(MouseButtons.None, Key.B),
                positiveY: new(MouseButtons.None, Key.C),
                negativeY: new(MouseButtons.None, Key.D));

            inputManager.AddAction(inputAction);

            inputAction.Triggered += action;
            inputManager.ReadInput();

            Assert.Equal(Vector.One, value);
        }
    }
}