using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FinalProject.Core;
using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;

namespace FinalProject.Scenes
{
    public class IntroScene : SceneBase
    {
        private readonly List<string> _frameNames;
        private readonly float _frameDuration;

        private List<Texture2D> _frames = new List<Texture2D>();
        private int _currentFrame = 0;
        private float _timer = 0f;

        private float _scale = 0.9f;
        private Action _onIntroFinished;

        public IntroScene(Game1 game, List<string> frameNames, float frameDuration = 0.4f, Action onIntroFinished = null)
            : base(game)
        {
            _frameNames = frameNames;
            _frameDuration = frameDuration;
            _onIntroFinished = onIntroFinished;
        }

        public override void Load()
        {
            _frames.Clear();

            foreach (var name in _frameNames)
            {
                _frames.Add(SpriteManager.LoadTexture(name));
            }
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            _timer += dt;

            if (_timer >= _frameDuration)
            {
                _timer = 0f;
                _currentFrame++;

                if (_currentFrame >= _frames.Count)
                {
                    _onIntroFinished?.Invoke();
                    _currentFrame = _frames.Count - 1; 
                }
            }
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            SpriteBatch.Begin();

            if (_currentFrame < _frames.Count)
            {
                Texture2D tex = _frames[_currentFrame];

                int scaledWidth = (int)(tex.Width * _scale);
                int scaledHeight = (int)(tex.Height * _scale);

                Vector2 pos = new Vector2(
                    (GraphicsDevice.Viewport.Width - scaledWidth) / 2f,
                    (GraphicsDevice.Viewport.Height - scaledHeight) / 2f
                );

                SpriteBatch.Draw(
                    tex,
                    pos,
                    null,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    _scale,
                    SpriteEffects.None,
                    0f
                );
            }

            SpriteBatch.End();
        }

        public override void Unload()
        {
            _frames.Clear();
        }
    }
}
