using Microsoft.Xna.Framework.Input;

namespace Toe
{
    public static class InputManager
    {
        private static KeyboardState _currentState;
        private static KeyboardState _previousState;

        public static void Update()
        {
            _previousState = _currentState;
            _currentState = Keyboard.GetState();
        }

        public static bool IsKeyPressed(Keys key)
        {
            return _currentState.IsKeyDown(key) && _previousState.IsKeyUp(key);
        }

        public static bool IsKeyDown(Keys key)
        {
            return _currentState.IsKeyDown(key);
        }
    }
}
