using FinalProject.Scenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Toe;

namespace FinalProject.Items
{
    public class Door
    {
        public Vector2 Position;
        public Texture2D Sprite;
        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Sprite.Width, Sprite.Height);

        private Game1 _game;
        private SceneID _targetScene;

        public Door(Game1 game, Texture2D sprite, Vector2 position, SceneID targetScene)
        {
            _game = game;
            Sprite = sprite;
            Position = position;
            _targetScene = targetScene;
        }

        public void Update(Player player)
        {
            if (player.Bounds.Intersects(Bounds))
            {
                //change sceen
                _game.LoadSceneByIndex(_targetScene);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Sprite, Position, Color.White);
        }
    }
}
