using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using MGGameLibrary;
using MGGameLibrary.Agent;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Coursework.Wave;

namespace Coursework
{
    public class Game1 : Game
    {
        
        string[] level =
        {
            "####################",
            "#Z,,,,,,,,,,,,,,,,Z#",
            "#,,##B###########,,#",
            "#,,#L...#L......#,,#",
            "#,,#....#.......B,,#",
            "#Z,B..P.#.......B,Z#",
            "#,,#....###.....#,,#",
            "#,,#L..........L#,,#",
            "#,,##############,,#",
            "#Z,,,,,,,,,,,,,,,,Z#",
            "####################",
        };
        
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _playerTexture;
        private Texture2D _bulletTexture;
        private Texture2D _wallTexture;
        private Texture2D _zombieTexture;
        private SpriteFont _font;
        private Texture2D _floorTexture;
        
        Player Player;
        private List<Bullet> _bullets = new List<Bullet>();
        KeyboardState _previousKeyboardState;
        MouseState mouseState;
        Obstacle _obstacle;
        WaveManager _waveManager;
        public Camera Camera { get; set; }
        
        LevelMap _levelMap;
        Texture2D _pixel;          // 1x1 white texture for debug lines
        bool _showPaths = true;    // toggle with F1

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _obstacle = new Obstacle(new Square(new Vector2(100, 100), 150));

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _playerTexture = Content.Load<Texture2D>("player");
            _bulletTexture = Content.Load<Texture2D>("bullet");
            _wallTexture = Content.Load<Texture2D>("wall");
            _zombieTexture = Content.Load<Texture2D>("zombie");
            _font = Content.Load<SpriteFont>("font");
            _floorTexture = Content.Load<Texture2D>("floor");
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
            _levelMap = new LevelMap(level);


            // Player must exist before the zombies target it
            Player = new Player(_playerTexture, _levelMap,this);
            Components.Add(Player);
            Player.Position = _levelMap.PlayerSpawn;
            _waveManager = new WaveManager(this, Player, _zombieTexture, _levelMap);
            Components.Add(_waveManager);
            
            Camera = new Camera(GraphicsDevice);
            Camera.Position = Player.Position;

            // TODO: use this.Content to load your game content here
        }
        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            
            Camera.Follow(Player.Centre, (float)gameTime.ElapsedGameTime.TotalSeconds, _levelMap.Bounds);
            
            KeyboardState currentKeyboardState = Keyboard.GetState();

            if (currentKeyboardState.IsKeyDown(Keys.E))
            {
                foreach (Barricade b in _levelMap.Barricades)
                {
                    Vector2 centre = b.Bounds.Center.ToVector2();
                    if (Vector2.Distance(Player.Centre, centre) < 100 && b.Health < b.MaxHealth)
                    {
                        b.Repair(1);
                        break;
                    }
                }
            }
            
            if (currentKeyboardState.IsKeyDown(Keys.Space) && !_previousKeyboardState.IsKeyDown(Keys.Space))
            {
                Vector2 mousePos = Camera.ScreenToWorld(new Vector2(mouseState.X, mouseState.Y));
                Bullet bullet = Player.gun.FireBullet(mousePos);
                if (bullet != null)
                {
                    _bullets.Add(bullet);
                    Components.Add(bullet);
                }
            }

            if (currentKeyboardState.IsKeyDown(Keys.F1) && !_previousKeyboardState.IsKeyDown(Keys.F1))
                _showPaths = !_showPaths;

            if (currentKeyboardState.IsKeyDown(Keys.R) && !_previousKeyboardState.IsKeyDown(Keys.R))
            {
                Player.gun.StartReload();
            }

            Player.gun.Update(gameTime);
            
            _previousKeyboardState = currentKeyboardState;
            
            base.Update(gameTime);

            
            Vector2 collisionNormal = Vector2.Zero;
            
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                Bullet bullet = _bullets[i];
                bool hitWall = false;
                foreach (Obstacle wall in _levelMap.Obstacles)
                {
                    if (wall.CollidesWith(bullet))
                    {
                        hitWall = true;
                        break;
                    }
                }
                if (hitWall)
                {
                    HandleDestroy(bullet, EventArgs.Empty);
                    continue; // skip the zombie checks for this bullet
                }


                foreach (Zombie zombie in _waveManager.Zombies)
                {
                    if (zombie.IsAlive && bullet.CollidesWith(zombie))
                    {
                        zombie.TakeDamage(25);
                        HandleDestroy(bullet, EventArgs.Empty); // remove it so it only hits once
                        break;
                    }
                }
            }

            // Zombie vs player - checked once per frame, independent of bullets.
            // Player's invulnerability window stops this hitting every single frame.
            foreach (Zombie zombie in _waveManager.Zombies)
            {
                if (zombie.IsAlive && Player.IsAlive && zombie.CollidesWith(Player, ref collisionNormal))
                {
                    Player.TakeDamage(25);
                }
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin(transformMatrix:Camera.Transform, samplerState: SamplerState.PointClamp);
            _levelMap.Draw(_spriteBatch, _wallTexture, _floorTexture);
            foreach (Bullet bullet in _bullets)
            {
                _spriteBatch.Draw(_bulletTexture, bullet.bounds, Color.White);
            }
            if (_showPaths)
                DrawZombiePaths();
            
            foreach (Zombie z in _waveManager.Zombies)
                _spriteBatch.DrawString(_font, z.StateName, z.Position - new Vector2(0, 20), Color.Yellow);
            _spriteBatch.End();
            
            _spriteBatch.Begin();
            
            _spriteBatch.DrawString(_font, "Player Health: " + Player.Health, new Vector2(10, 10), Color.White);
            _spriteBatch.DrawString(_font, "Wave: " + _waveManager.WaveNumber + "   Zombies left: " + _waveManager.ZombiesRemaining, new Vector2(10, 40), Color.White);
            if (!_waveManager.IsWaveInProgress)
                _spriteBatch.DrawString(_font, "Next wave in " + Math.Ceiling(_waveManager.TimeUntilNextWave), new Vector2(10, 70), Color.White);

            _spriteBatch.DrawString(_font, $"Ammo:{Player.gun._currentBullets}/ {Player.gun._capacity}", new Vector2(10, 300), Color.White);
            if (Player.gun.IsReloading)
            {
                _spriteBatch.DrawString(_font, "Reloading...", new Vector2(10, 100), Color.White);
            }
            else
            {
                _spriteBatch.DrawString(_font, "Press R to reload", new Vector2(10, 100), Color.White);
            }
            
            _spriteBatch.End();
            base.Draw(gameTime);
        }
        
        // Draws each zombie's A* path: grey for waypoints already passed, red for the rest,
        // and a yellow line to the waypoint it's currently steering towards
        private void DrawZombiePaths()
        {
            foreach (Zombie zombie in _waveManager.Zombies)
            {
                
                List<Vector2> path = zombie.Path;
                for (int i = 0; i < path.Count; i++)
                {
                    Color colour = i < zombie.PathIndex ? Color.Gray : Color.Red;
                    if (i > 0)
                        DrawLine(path[i - 1], path[i], colour, 2);
                    _spriteBatch.Draw(_pixel, new Rectangle((int)path[i].X - 4, (int)path[i].Y - 4, 8, 8), colour);
                }

                if (zombie.PathIndex < path.Count)
                    DrawLine(zombie.Centre, path[zombie.PathIndex], Color.Yellow, 2);
            }
        }

        private void DrawLine(Vector2 start, Vector2 end, Color colour, int thickness)
        {
            Vector2 edge = end - start;
            float angle = MathF.Atan2(edge.Y, edge.X);
            _spriteBatch.Draw(_pixel, start, null, colour, angle, new Vector2(0, 0.5f),
                new Vector2(edge.Length(), thickness), SpriteEffects.None, 0f);
        }

        private void HandleDestroy(object sender, EventArgs e)
        {
            if (sender is Bullet bullet)
            {
                _bullets.Remove(bullet);
                Components.Remove(bullet);
                bullet.Dispose();
            }
        }
    }
}
