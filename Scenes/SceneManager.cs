using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FinalProject.Scenes
{
    public class SceneManager
    {
        private SceneBase _currentScene;

        public void ChangeScene(SceneBase newScene)
        {
            _currentScene?.Unload();
            _currentScene = newScene;
            _currentScene.Load();
            
        }

        public void Update(GameTime gameTime)
        {
            _currentScene?.Update(gameTime);
        }

        public void Draw(GameTime gameTime)
        {
            _currentScene?.Draw(gameTime);
        }
    }
}
