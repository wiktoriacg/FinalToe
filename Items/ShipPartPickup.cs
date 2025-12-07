using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Toe;

namespace FinalProject.Items
{
    public class ShipPartPickup
    {
        private Texture2D _mapSprite;     
        private Texture2D _uiSprite;      
        public Vector2 Position;

        private bool _collected = false;
        private float _uiTimer = 0f;

        public bool IsCollected => _collected;
        public bool ShowUI => _uiTimer > 0f;

        public ShipPartPickup(Texture2D mapSprite, Texture2D uiSprite, Vector2 pos)
        {
            _mapSprite = mapSprite;
            _uiSprite = uiSprite;
            Position = pos;
        }

        public void Update(Player player, GameTime gameTime)
        {
            if (!_collected)
            {
                Rectangle playerBox = new Rectangle(
                    (int)player.Position.X,
                    (int)player.Position.Y,
                    32, 32);

                Rectangle itemBox = new Rectangle(
                    (int)Position.X,
                    (int)Position.Y,
                    _mapSprite.Width,
                    _mapSprite.Height);

                if (playerBox.Intersects(itemBox))
                {
                    _collected = true;
                    _uiTimer = 2.5f; 
                }
            }

            if (_uiTimer > 0)
                _uiTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        public void DrawMap(SpriteBatch spriteBatch)
        {
            if (!_collected)
                spriteBatch.Draw(_mapSprite, Position, Color.White);
        }

        public void DrawUI(SpriteBatch spriteBatch)
        {
            if (ShowUI)
            {
                int screenW = spriteBatch.GraphicsDevice.Viewport.Width;
                int screenH = spriteBatch.GraphicsDevice.Viewport.Height;

                spriteBatch.Draw(
                    _uiSprite,
                    new Vector2(screenW * 0.35f, screenH * 0.5f),   
                    null,
                    Color.White,
                    0f,
                    new Vector2(_uiSprite.Width / 2, _uiSprite.Height / 2),
                    0.5f,
                    SpriteEffects.None,
                    1f
                );
            }
        }
    }
}
