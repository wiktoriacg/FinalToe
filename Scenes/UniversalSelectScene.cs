using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using FinalProject.Core;
using System;
using System.Collections.Generic;

namespace FinalProject.Scenes
{
    public class UniversalSelectScene : SceneBase
    {
        private Texture2D _background;
        private Texture2D _hand;
        private float _bgScale;
        private float _handScale;

        private List<Vector2> _handPositions;
        private int _currentIndex = 0;

        private KeyboardState _oldKeyboard;
        private Action<int> _onSelected;

        private string _bgName;
        private string _handName;

        public UniversalSelectScene(Game1 game, string backgroundName, string handName, float bgScale, float handScale, List<Vector2> handPositions, Action<int> onSelected)
            : base(game)
        {
            _bgName = backgroundName;
            _handName = handName;
            _bgScale = bgScale;
            _handScale = handScale;
            _handPositions = handPositions;
            _onSelected = onSelected;
        }

        public override void Load()
        {
            _currentIndex = 0;
            _background = SpriteManager.LoadTexture(_bgName);
            _hand = SpriteManager.LoadTexture(_handName);
            //_oldKeyboard = new KeyboardState();
            _oldKeyboard = Keyboard.GetState();
        }

        public override void Update(GameTime gameTime)
        {
            var k = Keyboard.GetState();

            if (k.IsKeyDown(Keys.Down) && _oldKeyboard.IsKeyUp(Keys.Down))
            {
                _currentIndex++;
                if (_currentIndex >= _handPositions.Count)
                    _currentIndex = 0;
            }

            if (k.IsKeyDown(Keys.Up) && _oldKeyboard.IsKeyUp(Keys.Up))
            {
                _currentIndex--;
                if (_currentIndex < 0)
                    _currentIndex = _handPositions.Count - 1;
            }

            if (k.IsKeyDown(Keys.Enter) && _oldKeyboard.IsKeyUp(Keys.Enter))
            {
                _onSelected?.Invoke(_currentIndex);
            }

            _oldKeyboard = k;
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            SpriteBatch.Begin();

            int w = (int)(_background.Width * _bgScale);
            int h = (int)(_background.Height * _bgScale);
            Vector2 pos = new Vector2(
                (GraphicsDevice.Viewport.Width - w) / 2f,
                (GraphicsDevice.Viewport.Height - h) / 2f
            );

            SpriteBatch.Draw(_background, pos, null, Color.White, 0f, Vector2.Zero, _bgScale, SpriteEffects.None, 0f);
            SpriteBatch.Draw(_hand, _handPositions[_currentIndex], null, Color.White, 0f, Vector2.Zero, _handScale, SpriteEffects.None, 0f);

            SpriteBatch.End();
        }

        public override void Unload()
        {
            _background = null;
            _hand = null;
        }
    }
}
