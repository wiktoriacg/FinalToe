using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using FinalProject.UI;

namespace FinalProject.Enemies
{
    public class Enemy
    {
        public Vector2 Position;

        private float _speed = 0.5f;
        private float _chaseSpeed = 1.0f;

        private Rectangle _movementArea;
        private Vector2 _velocity;

        private Texture2D[] _walkUp;
        private Texture2D[] _walkDown;
        private Texture2D[] _walkLeft;
        private Texture2D[] _walkRight;

        private int _animIndex = 0;
        private float _animTimer = 0;

        private HUD _hud;

        public enum Dir { Up, Down, Left, Right }
        public enum State { Patrol, Chase }

        private Dir _currentDir = Dir.Down;
        private State _state = State.Patrol;

        private float _patrolT = 0;
        private bool _patrolForward = true;

        public Enemy(
            Vector2 startPos,
            Rectangle patrolArea,
            Texture2D[] up,
            Texture2D[] down,
            Texture2D[] left,
            Texture2D[] right,
            HUD hud)
        {
            Position = startPos;
            _movementArea = patrolArea;

            _walkUp = up;
            _walkDown = down;
            _walkLeft = left;
            _walkRight = right;

            _hud = hud;

            _currentDir = Dir.Down;
        }

        public void Update(GameTime time, Vector2 playerPos)
        {
            float dt = (float)time.ElapsedGameTime.TotalSeconds;

            float distance = Vector2.Distance(Position, playerPos);
            _state = distance < 220f ? State.Chase : State.Patrol;

            if (_state == State.Chase)
            {
                Vector2 dir = Vector2.Normalize(playerPos - Position);
                _velocity = dir * _chaseSpeed;

                if (Math.Abs(dir.X) > Math.Abs(dir.Y))
                    _currentDir = dir.X > 0 ? Dir.Right : Dir.Left;
                else
                    _currentDir = dir.Y > 0 ? Dir.Down : Dir.Up;
            }
            else
            {
                float patrolSpeed = 0.25f;

                _patrolT += (_patrolForward ? patrolSpeed : -patrolSpeed) * dt;

                if (_patrolT > 1f) { _patrolT = 1f; _patrolForward = false; }
                if (_patrolT < 0f) { _patrolT = 0f; _patrolForward = true; }

                Vector2 min = _movementArea.Location.ToVector2();
                Vector2 max = min + new Vector2(_movementArea.Width, _movementArea.Height);

                float px = MathHelper.Lerp(min.X, max.X, _patrolT);
                float py = MathHelper.Lerp(min.Y, max.Y, _patrolT);

                Vector2 target = new Vector2(px, py);

                Vector2 dir = target - Position;
                if (dir.LengthSquared() > 0.1f)
                {
                    dir.Normalize();
                    _velocity = dir * patrolSpeed;

                    if (Math.Abs(dir.X) > Math.Abs(dir.Y))
                        _currentDir = dir.X > 0 ? Dir.Right : Dir.Left;
                    else
                        _currentDir = dir.Y > 0 ? Dir.Down : Dir.Up;
                }
                else
                {
                    _velocity = Vector2.Zero;
                }
            }

            Position += _velocity;

            if (_velocity.LengthSquared() > 0.01f)
            {
                _animTimer += dt;
                if (_animTimer > 0.4f)
                {
                    _animIndex++;
                    if (_animIndex >= _walkDown.Length)
                        _animIndex = 0;

                    _animTimer = 0;
                }
            }
            else
            {
                _animIndex = 0;
            }

            Rectangle me = new Rectangle((int)Position.X - 16, (int)Position.Y - 16, 32, 32);
            Rectangle pl = new Rectangle((int)playerPos.X - 16, (int)playerPos.Y - 16, 32, 32);

            if (me.Intersects(pl))
                DamagePlayer();
        }

        private void DamagePlayer()
        {
            for (int i = 2; i >= 0; i--)
            {
                _hud.SetStarVisible(i, false);
                break;
            }
        }

        public void Draw(SpriteBatch sb)
        {
            Texture2D tex;

            switch (_currentDir)
            {
                case Dir.Up: tex = _walkUp[_animIndex]; break;
                case Dir.Down: tex = _walkDown[_animIndex]; break;
                case Dir.Left: tex = _walkLeft[_animIndex]; break;
                case Dir.Right: tex = _walkRight[_animIndex]; break;
                default: tex = _walkDown[_animIndex]; break;
            }

            Vector2 origin = new Vector2(tex.Width / 2f, tex.Height / 2f);

            sb.Draw(tex, Position, null, Color.White, 0f, origin, 1f, SpriteEffects.None, 0f);
        }
    }
}
