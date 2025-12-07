using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using FinalProject.Core;
using FinalProject.Scenes;

namespace FinalProject
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        public SceneManager SceneManager { get; private set; }
        public SceneID CurrentSceneIndex = SceneID.PlayerSelect;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            SceneManager = new SceneManager();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            SpriteManager.Initialize(Content);

            var frames = new List<string>()
            {
                "intro/frame1","intro/frame2","intro/frame3","intro/frame4","intro/frame5","intro/frame6","intro/frame7","intro/frame8",
                "intro/frame9","intro/frame10","intro/frame11","intro/frame12","intro/frame13","intro/frame14","intro/frame15","intro/frame16",
                "intro/frame17","intro/frame18","intro/frame19","intro/frame20","intro/frame21","intro/frame22","intro/frame23","intro/frame24",
                "intro/frame25","intro/frame26","intro/frame27","intro/frame28","intro/frame29","intro/frame30","intro/frame31","intro/frame32",
                "intro/frame33","intro/frame34","intro/frame35","intro/frame36","intro/frame37","intro/frame38","intro/frame39","intro/frame40",
                "intro/frame41","intro/frame42","intro/frame43","intro/frame44"
            };

            SceneManager.ChangeScene(
                new IntroScene(this, frames, 0.7f, () =>
                {
                    LoadSceneByIndex(SceneID.PlayerSelect);
                })
            );
        }

        public void NextScene()
        {
            CurrentSceneIndex++;
            LoadSceneByIndex(CurrentSceneIndex);
        }

        public void LoadSceneByIndex(SceneID index)
        {
            switch (index)
            {
                case SceneID.PlayerSelect:
                    SceneManager.ChangeScene(CreatePlayerSelectScene());
                    break;

                case SceneID.WorldSelect:
                    SceneManager.ChangeScene(CreateWorldSelectScene());
                    break;

                case SceneID.Map1:
                    SceneManager.ChangeScene(new Map1Scene(this, "maps/level1"));
                    break;
                case SceneID.Map2:
                    SceneManager.ChangeScene(new Map2Scene(this, "maps/level1"));
                    break;
                case SceneID.Map3:
                    SceneManager.ChangeScene(new Map3Scene(this, "maps/level1"));
                    break;
                case SceneID.Map4:
                    SceneManager.ChangeScene(new Map4Scene(this, "maps/level1"));
                    break;
                case SceneID.Map5:
                    SceneManager.ChangeScene(new Map5Scene(this, "maps/level1"));
                    break;
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            SceneManager.Update(gameTime);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            SceneManager.Draw(gameTime);
            base.Draw(gameTime);
        }

        private SceneBase CreatePlayerSelectScene()
        {
            return new UniversalSelectScene(
                this,
                "select/UIplayer",
                "select/hand",
                0.85f,
                1.0f,
                new List<Vector2>()
                {
                    new Vector2(80, 200),
                    new Vector2(80, 270),
                    new Vector2(80, 340)
                },
                selectedIndex =>
                {
                    NextScene();
                }
            );
        }

        private SceneBase CreateWorldSelectScene()
        {
            return new UniversalSelectScene(
                this,
                "select/fixedword",
                "select/hand",
                0.85f,
                1.0f,
                new List<Vector2>()
                {
                    new Vector2(80, 200),
                    new Vector2(80, 270),
                    new Vector2(80, 340),
                    //new Vector2(80, 410)
                },
                selectedIndex =>
                {
                    NextScene();
                }
            );
        }
    }
}
