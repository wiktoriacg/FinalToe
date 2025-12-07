using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Toe
{
    public class BoxCollision : GameObject
    {
        private Player _player;
        private Rectangle _bounds;
        public bool IsPicked { get; private set; }
        private Texture2D _pixel;

        public BoxCollision(Texture2D sprite, Vector2 position, Player player, GraphicsDevice graphicsDevice)
            : base(sprite, position)
        {
            _player = player;
            _bounds = new Rectangle((int)position.X, (int)position.Y, sprite.Width, sprite.Height);
            _pixel = new Texture2D(graphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        public override void Update(GameTime gameTime)
        {
            if (IsPicked) return;

            Rectangle playerRect = new Rectangle(
                (int)_player.Position.X,
                (int)_player.Position.Y,
                _player.Sprite.Width,
                _player.Sprite.Height);

            if (playerRect.Intersects(_bounds))
            {
                IsPicked = true;
            }

            base.Update(gameTime);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!IsPicked)
            {
                spriteBatch.Draw(Sprite, Position, Color.White);
                DrawRectangle(spriteBatch, _bounds, Color.LimeGreen);
            }
        }

        private void DrawRectangle(SpriteBatch spriteBatch, Rectangle rect, Color color)
        {
            spriteBatch.Draw(_pixel, new Rectangle(rect.Left, rect.Top, rect.Width, 2), color);
            spriteBatch.Draw(_pixel, new Rectangle(rect.Left, rect.Bottom, rect.Width, 2), color);
            spriteBatch.Draw(_pixel, new Rectangle(rect.Left, rect.Top, 2, rect.Height), color);
            spriteBatch.Draw(_pixel, new Rectangle(rect.Right, rect.Top, 2, rect.Height), color);
        }
    }
}
