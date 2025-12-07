using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace FinalProject.Core
{
    public static class SpriteManager
    {
        private static ContentManager _content;
        private static Dictionary<string, Texture2D> _textures = new Dictionary<string, Texture2D>();

        public static void Initialize(ContentManager content)
        {
            _content = content;
        }

        public static Texture2D LoadTexture(string name)
        {
            if (!_textures.ContainsKey(name))
            {
                Texture2D tex = _content.Load<Texture2D>(name);
                _textures.Add(name, tex);
            }

            return _textures[name];
        }

        public static Texture2D GetTexture(string name)
        {
            return _textures[name];
        }
        public static void Clear()
        {
            _textures.Clear();
        }
    }
}
