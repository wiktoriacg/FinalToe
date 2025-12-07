using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Toe
{
    public class Camera
    {
        private GraphicsDevice _graphicsDevice;
        public Vector2 Position { get; private set; } = Vector2.Zero;
        public Matrix Transform { get; private set; } = Matrix.Identity;

        public Camera(GraphicsDevice graphicsDevice)
        {
            _graphicsDevice = graphicsDevice;
        }

        public void Update(Vector2 playerPosition)
        {
            float screenWidth = _graphicsDevice.Viewport.Width;
            float screenHeight = _graphicsDevice.Viewport.Height;

            Position = new Vector2(
                playerPosition.X - screenWidth / 2,
                playerPosition.Y - screenHeight / 2
            );

            Transform = Matrix.CreateTranslation(new Vector3(-Position, 0f));
        }
    }
}
