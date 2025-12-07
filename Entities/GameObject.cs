using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Toe
{
    public class GameObject
    {
        public Texture2D Sprite { get; protected set; }
        public Vector2 Position { get; protected set; }
        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Sprite.Width, Sprite.Height);

        public GameObject(Texture2D sprite, Vector2 position)
        {
            Sprite = sprite;
            Position = position;
        }

        public virtual void Update(GameTime gameTime) { }
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (Sprite != null)
                spriteBatch.Draw(Sprite, Position, Color.White);
        }
    }
}
