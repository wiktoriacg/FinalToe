using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FinalProject.Items;

namespace FinalProject.UI
{
    public class PresentListUI
    {
        private Texture2D _background;
        private Texture2D _highlight;

        public bool IsVisible = false;

        private GiftInventory _inventory;

        private int _selectedIndex = 0;

        public int SelectedIndex => _selectedIndex;

        public PresentListUI(Texture2D background, Texture2D highlight, GiftInventory inv)
        {
            _inventory = inv;
            _background = background;
            _highlight = highlight;
        }

        public void Next()
        {
            if (_inventory.Gifts.Count == 0) return;
            _selectedIndex = (_selectedIndex + 1) % _inventory.Gifts.Count;
        }

        public void Previous()
        {
            if (_inventory.Gifts.Count == 0) return;
            _selectedIndex--;
            if (_selectedIndex < 0) _selectedIndex = _inventory.Gifts.Count - 1;
        }

        public void Draw(SpriteBatch spriteBatch, GraphicsDevice device)
        {
            if (!IsVisible) return;

            var vp = device.Viewport;

            Vector2 center = new Vector2(vp.Width / 2, vp.Height / 2);

            float bgScale = 2f; //scale of background presentlist
            Vector2 bgOrigin = new Vector2(_background.Width / 2f, _background.Height / 2f);

            spriteBatch.Draw(
                _background,
                center,
                null,
                Color.White,
                0f,
                bgOrigin,
                bgScale,
                SpriteEffects.None,
                0f
            );

            
            int cols = 2;
            int rows = 3;
            int max = cols * rows;

            int iconSize = 40;     // gift sizes
            int spacing = 50;      // space between gifts in row 
            int colSpacing = 400;   //space between gift in col
            float offsetLeft = -240f; //more to left
            float offsetUp = -20f;  //more up


            //Vector2 startPos = center - new Vector2((cols - 1) * spacing / 2, (rows - 1) * spacing / 2);
            Vector2 startPos = center - new Vector2((cols - 1) * spacing / 2, (rows - 1) * spacing / 2);
            startPos.X += offsetLeft;
            startPos.Y += offsetUp;

            for (int i = 0; i < _inventory.Gifts.Count && i < max; i++)
            {
                int row = i / cols;
                int col = i % cols;

                Vector2 pos = new Vector2(
                    //startPos.X + col * spacing,
                    startPos.X + col * colSpacing,
                    startPos.Y + row * spacing
                );

                var icon = _inventory.Gifts[i].Icon;
                spriteBatch.Draw(
                    icon,
                    new Rectangle((int)pos.X - iconSize / 2, (int)pos.Y - iconSize / 2, iconSize, iconSize),
                    Color.White
                );

                
                if (i == _selectedIndex)
                {
                    int border = iconSize + 10;
                    int half = border / 2;

                    // Top
                    spriteBatch.Draw(_highlight,
                        new Rectangle((int)(pos.X - half), (int)(pos.Y - half), border, 2),
                        Color.White);

                    // Bottom
                    spriteBatch.Draw(_highlight,
                        new Rectangle((int)(pos.X - half), (int)(pos.Y + half - 2), border, 2),
                        Color.White);

                    // Left
                    spriteBatch.Draw(_highlight,
                        new Rectangle((int)(pos.X - half), (int)(pos.Y - half), 2, border),
                        Color.White);

                    // Right
                    spriteBatch.Draw(_highlight,
                        new Rectangle((int)(pos.X + half - 2), (int)(pos.Y - half), 2, border),
                        Color.White);
                }
            }
        }
    }
}
