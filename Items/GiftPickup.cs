using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Toe;

namespace FinalProject.Items
{
    public class GiftPickUp : GameObject
    {
        private GiftInventory _inventory;
        private Texture2D _icon;

        public bool IsCollected = false;

        public GiftPickUp(Texture2D sprite, Texture2D icon, Vector2 position, GiftInventory inv)
            : base(sprite, position)
        {
            _inventory = inv;
            _icon = icon;
        }

        public void Update(Player player)
        {
            if (IsCollected) return;
            //collision
            Rectangle giftRect = new Rectangle(
                (int)Position.X - Sprite.Width / 2,
                (int)Position.Y - Sprite.Height / 2,
                Sprite.Width,
                Sprite.Height
            );

            Rectangle playerRect = new Rectangle(
                (int)player.Position.X - 16,
                (int)player.Position.Y - 16,
                32,
                32
            );

            if (giftRect.Intersects(playerRect))
            {
                TryCollect();
            }
        }

        private void TryCollect()
        {
            if (_inventory.Gifts.Count >= 6)
                return; // if reach max -> nothing happend

            _inventory.AddGift(new Gift(_icon));
            IsCollected = true;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!IsCollected)
                base.Draw(spriteBatch);
        }
    }
}
