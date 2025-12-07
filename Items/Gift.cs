using Microsoft.Xna.Framework.Graphics;

namespace FinalProject.Items
{
    public class Gift
    {
        public Texture2D Icon { get; private set; }

        public Gift(Texture2D icon)
        {
            Icon = icon;
        }
    }
}
