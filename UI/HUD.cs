using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace FinalProject.UI
{
    public class HUD
    {
        private Texture2D _background;    
        private Texture2D _star;          

        private List<bool> _starsVisible;

        public HUD(Texture2D background, Texture2D star, int starCount = 3)
        {
            _background = background;
            _star = star;

            _starsVisible = new List<bool>();
            for (int i = 0; i < starCount; i++)
                _starsVisible.Add(true); // all stars vissible
        }

        public void SetStarVisible(int index, bool visible)
        {
            if (index >= 0 && index < _starsVisible.Count)
                _starsVisible[index] = visible;
        }

        public void Draw(SpriteBatch spriteBatch, GraphicsDevice device)
        {
            var vp = device.Viewport;
            Vector2 centerBottom = new Vector2(vp.Width / 2f , vp.Height - 50); // change of draw 

            Vector2 bgOrigin = new Vector2(_background.Width / 2f, _background.Height / 2f);
            spriteBatch.Draw(
                _background,
                centerBottom,
                null,
                Color.White,
                0f,
                bgOrigin,
                1f,
                SpriteEffects.None,
                0f
            );

            // Drawing stars
            int starSpacing = 30; // space between stars
            int starSize = 20;    // star sizes
            Vector2 starsOffset = new Vector2(-80, 15);

            for (int i = 0; i < _starsVisible.Count; i++)
            {
                if (!_starsVisible[i]) continue;

                Vector2 pos = centerBottom + new Vector2((i - 1) * starSpacing, 0) + starsOffset; 

                spriteBatch.Draw(
                    _star,
                    new Rectangle((int)(pos.X - starSize / 2), (int)(pos.Y - starSize / 2), starSize, starSize),
                    Color.White
                );
            }
        }
    }
}
