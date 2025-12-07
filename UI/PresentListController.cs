using Microsoft.Xna.Framework.Input;
using FinalProject.UI;
using FinalProject.Items;

namespace FinalProject.UI
{
    public class PresentListController
    {
        private PresentListUI _ui;
        private GiftInventory _inventory;

        private KeyboardState _old;

        public PresentListController(PresentListUI ui, GiftInventory inv)
        {
            _ui = ui;
            _inventory = inv;
        }

        public void Update()
        {
            var k = Keyboard.GetState();

            // when B closing/opening list
            if (IsKeyPressed(k, Keys.B))
            {
                //System.Diagnostics.Debug.WriteLine("B IS HELD");
                _ui.IsVisible = !_ui.IsVisible;
            }

            if (_ui.IsVisible)
            {
                if (IsKeyPressed(k, Keys.Right))
                    _ui.Next();
                if (IsKeyPressed(k, Keys.Left))
                    _ui.Previous();
                if (IsKeyPressed(k, Keys.Up))
                    _ui.Previous();
                if (IsKeyPressed(k, Keys.Down))
                    _ui.Next();

                // when A choice of present
                if (IsKeyPressed(k, Keys.A))
                {
                    if (_inventory.Gifts.Count > 0)
                    {
                        _inventory.RemoveGift(_ui.SelectedIndex);

                        if (_ui.SelectedIndex >= _inventory.Gifts.Count)
                            _ui.Previous();
                    }

                    _ui.IsVisible = false;
                }
            }

            _old = k;
        }

        private bool IsKeyPressed(KeyboardState now, Keys key)
        {
            return now.IsKeyDown(key) && _old.IsKeyUp(key);
        }
    }
}
