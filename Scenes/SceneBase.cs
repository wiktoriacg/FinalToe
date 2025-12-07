using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FinalProject.Scenes
{
    public abstract class SceneBase
    {
        protected Game1 Game;
        protected GraphicsDevice GraphicsDevice;
        protected SpriteBatch SpriteBatch;

        public SceneBase(Game1 game)
        {
            Game = game;
            GraphicsDevice = game.GraphicsDevice;
            SpriteBatch = new SpriteBatch(GraphicsDevice);
        }

        public abstract void Load();
        public abstract void Update(GameTime gameTime);
        public abstract void Draw(GameTime gameTime);
        public abstract void Unload();
    }
}
