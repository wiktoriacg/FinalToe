using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FinalProject.Core;
using Toe;
using System.Collections.Generic;
using FinalProject.Items;
using FinalProject.UI;
using FinalProject.Enemies;

namespace FinalProject.Scenes
{
    public class Map1Scene : SceneBase
    {
        private Texture2D _tilemap;
        private string _tilemapName;
        private Player _player;
        private Camera _camera;
        private GiftInventory _presentInventory;
        private PresentListUI _presentListUI;
        private PresentListController _presentListController;
        private HUD _hud;
        private List<GiftPickUp> _pickups = new List<GiftPickUp>();
        private List<Enemy> _enemies = new List<Enemy>();
        private Door _door;
        private List<ShipPartPickup> _shipParts = new List<ShipPartPickup>();



        public Map1Scene(Game1 game, string tilemapName) : base(game)
        {
            _tilemapName = tilemapName;
        }

        public override void Load()
        {
            _tilemap = SpriteManager.LoadTexture(_tilemapName);

            var walkDown = new Texture2D[]
            {
                SpriteManager.LoadTexture("player/walk_down1"),
                SpriteManager.LoadTexture("player/walk_down2"),
                SpriteManager.LoadTexture("player/walk_down3"),
                SpriteManager.LoadTexture("player/walk_down4")
            };
            var walkUp = new Texture2D[]
            {
                SpriteManager.LoadTexture("player/walk_up1"),
                SpriteManager.LoadTexture("player/walk_up2"),
                SpriteManager.LoadTexture("player/walk_up3"),
                SpriteManager.LoadTexture("player/walk_up4")
            };
            var walkLeft = new Texture2D[]
            {
                SpriteManager.LoadTexture("player/walk_left1"),
                SpriteManager.LoadTexture("player/walk_left2"),
                SpriteManager.LoadTexture("player/walk_left3"),
                SpriteManager.LoadTexture("player/walk_left4")
            };
            var walkRight = new Texture2D[]
            {
                SpriteManager.LoadTexture("player/walk_right1"),
                SpriteManager.LoadTexture("player/walk_right2"),
                SpriteManager.LoadTexture("player/walk_right3"),
                SpriteManager.LoadTexture("player/walk_right4")
            };

            _player = new Player(
                new Dictionary<Player.Direction, Texture2D[]>()
                {
                    { Player.Direction.Down, walkDown },
                    { Player.Direction.Up, walkUp },
                    { Player.Direction.Left, walkLeft },
                    { Player.Direction.Right, walkRight },
                },
                new Dictionary<Player.Direction, Texture2D[]>()
                {
                    { Player.Direction.Down, walkDown },
                    { Player.Direction.Up, walkUp },
                    { Player.Direction.Left, walkLeft },
                    { Player.Direction.Right, walkRight },
                },
                SpriteManager.LoadTexture("player/walk_down1"),
                new Vector2(500, 750)
            );

            _camera = new Camera(GraphicsDevice);
            _presentInventory = new GiftInventory();
            _presentListUI = new PresentListUI(
                SpriteManager.LoadTexture("ui/present_list_bg"),
                SpriteManager.LoadTexture("ui/highlight"),
                _presentInventory
            );

            _presentListController = new PresentListController(_presentListUI, _presentInventory);

            // test
            _presentInventory.AddGift(new Gift(SpriteManager.LoadTexture("ui/present1")));
            _presentInventory.AddGift(new Gift(SpriteManager.LoadTexture("ui/present1")));
            _presentInventory.AddGift(new Gift(SpriteManager.LoadTexture("ui/present1")));
            _presentInventory.AddGift(new Gift(SpriteManager.LoadTexture("ui/present1")));
            

            _hud = new HUD(
                SpriteManager.LoadTexture("ui/healthbar"),
                SpriteManager.LoadTexture("ui/star"),
                3
            );

            _pickups.Add(new GiftPickUp(
                SpriteManager.LoadTexture("ui/present1"),   // present on map
                SpriteManager.LoadTexture("ui/present1"),            // icon to UI
                new Vector2(700, 700),                               // position
                _presentInventory                                    
            ));

            _enemies.Add(new Enemy(
                new Vector2(700, 850),
                new Rectangle(500, 600, 300, 250), // patrol range
                new Texture2D[] { SpriteManager.LoadTexture("enemy/bees_up1"), SpriteManager.LoadTexture("enemy/bees_up2") },
                new Texture2D[] { SpriteManager.LoadTexture("enemy/bees_down1"), SpriteManager.LoadTexture("enemy/bees_down2") },
                new Texture2D[] { SpriteManager.LoadTexture("enemy/bees_left1"), SpriteManager.LoadTexture("enemy/bees_left2") },
                new Texture2D[] { SpriteManager.LoadTexture("enemy/bees_right1"), SpriteManager.LoadTexture("enemy/bees_right2") },
                _hud
            ));
            _door = new Door(
                Game,
                SpriteManager.LoadTexture("item/Elevator"),
                new Vector2(1600, 1200),
                SceneID.Map2  
            );
            _shipParts.Add(new ShipPartPickup(
                SpriteManager.LoadTexture("item/shipPart"),     // sprite on map
                SpriteManager.LoadTexture("item/part1"),      // sprite ui
                new Vector2(600, 700)
            ));


        }

        public override void Update(GameTime gameTime)
        {
            InputManager.Update();
            _player.Update(gameTime);
            _camera.Update(_player.Position);
            _presentListController.Update();
            foreach (var p in _pickups)
                p.Update(_player);

            // delate pick up items
            _pickups.RemoveAll(p => p.IsCollected);

            foreach (var e in _enemies)
                e.Update(gameTime, _player.Position);
            _door.Update(_player);
            foreach (var part in _shipParts)
                part.Update(_player, gameTime);

            _shipParts.RemoveAll(p => p.IsCollected && !p.ShowUI);


        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            SpriteBatch.Begin(transformMatrix: _camera.Transform);

            SpriteBatch.Draw(_tilemap, Vector2.Zero, Color.White);
            _player.Draw(SpriteBatch);
            foreach (var p in _pickups)
                p.Draw(SpriteBatch);
            foreach (var part in _shipParts)
                part.DrawMap(SpriteBatch);
            foreach (var e in _enemies)
                e.Draw(SpriteBatch);
            _door.Draw(SpriteBatch);

            SpriteBatch.End();

            SpriteBatch.Begin();

            _presentListUI.Draw(SpriteBatch, GraphicsDevice);
            _hud.Draw(SpriteBatch, GraphicsDevice);

            foreach (var part in _shipParts)
                part.DrawUI(SpriteBatch);

            SpriteBatch.End();
        }

        public override void Unload()
        {
            _tilemap = null;
            _player = null;
        }
    }
}
