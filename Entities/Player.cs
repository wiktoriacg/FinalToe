using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Toe
{
    public class Player : GameObject
    {
        private float _speed = 80f;
        private float _frameTime = 0.15f;
        private float _frameTimer;
        private int _currentFrame;

        public enum Direction { Down, Up, Left, Right }
        private Direction _currentDir = Direction.Down;

        private Dictionary<Direction, Texture2D[]> _normalAnimations;
        private Dictionary<Direction, Texture2D[]> _sneakAnimations;
        private Dictionary<Direction, Texture2D[]> _currentAnimations;

        private Texture2D _idleSprite;
        private bool _isSneaking = false;

        public Player(
            Dictionary<Direction, Texture2D[]> normalAnimations,
            Dictionary<Direction, Texture2D[]> sneakAnimations,
            Texture2D idleSprite,
            Vector2 position
        ) : base(idleSprite, position)
        {
            _normalAnimations = normalAnimations;
            _sneakAnimations = sneakAnimations;
            _currentAnimations = _normalAnimations;
            _idleSprite = idleSprite;
        }

        public void Sneak(bool enable)
        {
            _isSneaking = enable;
            _currentAnimations = _isSneaking ? _sneakAnimations : _normalAnimations;
            _speed = _isSneaking ? 50f : 80f;
        }

        public override void Update(GameTime gameTime)
        {
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            KeyboardState ks = Keyboard.GetState();

            Vector2 direction = Vector2.Zero;
            if (ks.IsKeyDown(Keys.Down)) { direction.Y += 1; _currentDir = Direction.Down; }
            if (ks.IsKeyDown(Keys.Up)) { direction.Y -= 1; _currentDir = Direction.Up; }
            if (ks.IsKeyDown(Keys.Left)) { direction.X -= 1; _currentDir = Direction.Left; }
            if (ks.IsKeyDown(Keys.Right)) { direction.X += 1; _currentDir = Direction.Right; }

            if (direction != Vector2.Zero)
            {
                direction.Normalize();
                Position += direction * _speed * delta;

                _frameTimer += delta;
                if (_frameTimer >= _frameTime)
                {
                    _frameTimer = 0f;
                    _currentFrame = (_currentFrame + 1) % _currentAnimations[_currentDir].Length;
                }
                Sprite = _currentAnimations[_currentDir][_currentFrame];
            }
            else
            {
                Sprite = _idleSprite;
                _currentFrame = 0;
                _frameTimer = 0;
            }
        }
    }
}
