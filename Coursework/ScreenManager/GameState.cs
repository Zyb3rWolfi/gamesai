using System;
using System.Collections.Generic;
using Coursework.Wave;
using MGGameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Coursework
{
    // The screen where the game is actually played
    public class GameState : ScreenState
    {
        private readonly string[] _level =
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

        // Assets: loaded once, in the constructor
        private readonly SpriteBatch _spriteBatch;
        private readonly Texture2D _playerTexture;
        private readonly Texture2D _bulletTexture;
        private readonly Texture2D _wallTexture;
        private readonly Texture2D _zombieTexture;
        private readonly Texture2D _floorTexture;
        private readonly Texture2D _pixel;          // 1x1 white texture for debug lines
        private readonly SpriteFont _font;

        // World: rebuilt every time the screen is entered
        private Player _player;
        private LevelMap _levelMap;
        private WaveManager _waveManager;
        private Camera _camera;
        private readonly List<Bullet> _bullets = new List<Bullet>();

        private KeyboardState _previousKeyboardState;
        private bool _showPaths = true;    // toggle with F1

        // ScreenManager uses this to switch to the game over screen
        public bool IsPlayerDead => _player.Health <= 0;

        public GameState(Game game) : base(game)
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _playerTexture = Game.Content.Load<Texture2D>("player");
            _bulletTexture = Game.Content.Load<Texture2D>("bullet");
            _wallTexture = Game.Content.Load<Texture2D>("wall");
            _zombieTexture = Game.Content.Load<Texture2D>("zombie");
            _floorTexture = Game.Content.Load<Texture2D>("floor");
            _font = Game.Content.Load<SpriteFont>("font");
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        // Components are added here, not in the constructor, so the player and the
        // waves don't run while the flash/title screens are showing
        public override void OnEnter()
        {
            _levelMap = new LevelMap(_level);

            // Player must exist before the zombies target it
            _player = new Player(_playerTexture, _levelMap, Game);
            _player.Position = _levelMap.PlayerSpawn;
            Game.Components.Add(_player);

            _waveManager = new WaveManager(Game, _player, _zombieTexture, _levelMap);
            Game.Components.Add(_waveManager);

            _camera = new Camera(GraphicsDevice);
            _camera.Position = _player.Position;
            ((Game1)Game).Camera = _camera;    // Entity.Draw reads the camera from Game1

            // The Space press that started the game shouldn't also fire a bullet
            _previousKeyboardState = Keyboard.GetState();
        }

        public override void OnExit()
        {
            for (int i = _bullets.Count - 1; i >= 0; i--)
                DestroyBullet(_bullets[i]);

            _waveManager.Reset();    // removes the zombies
            Game.Components.Remove(_waveManager);
            Game.Components.Remove(_player);
        }

        public override void OnUpdate(float seconds)
        {
            _camera.Follow(_player.Centre, seconds, _levelMap.Bounds);
            HandleInput();
            HandleCollisions();
        }

        private void HandleInput()
        {
            KeyboardState currentKeyboardState = Keyboard.GetState();

            if (currentKeyboardState.IsKeyDown(Keys.E))
            {
                foreach (Barricade b in _levelMap.Barricades)
                {
                    Vector2 centre = b.Bounds.Center.ToVector2();
                    if (Vector2.Distance(_player.Centre, centre) < 100 && b.Health < b.MaxHealth)
                    {
                        b.Repair(1);
                        break;
                    }
                }
            }
            
            if (currentKeyboardState.IsKeyDown(Keys.Space) && !_previousKeyboardState.IsKeyDown(Keys.Space))
            {
                MouseState mouse = Mouse.GetState();
                Vector2 mousePos = _camera.ScreenToWorld(new Vector2(mouse.X, mouse.Y));
                Bullet bullet = _player.gun.FireBullet(mousePos);
                if (bullet != null)
                {
                    _bullets.Add(bullet);
                    Game.Components.Add(bullet);
                }
            }

            if (currentKeyboardState.IsKeyDown(Keys.F1) && !_previousKeyboardState.IsKeyDown(Keys.F1))
                _showPaths = !_showPaths;

            if (currentKeyboardState.IsKeyDown(Keys.R) && !_previousKeyboardState.IsKeyDown(Keys.R))
            {
                _player.gun.StartReload();
            }

            _previousKeyboardState = currentKeyboardState;
        }

        private void HandleCollisions()
        {
            List<Zombie> zombies = _waveManager.Zombies;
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
                    DestroyBullet(bullet);
                    continue; // skip the zombie checks for this bullet
                }


                foreach (Zombie zombie in _waveManager.Zombies)
                {
                    if (zombie.IsAlive && bullet.CollidesWith(zombie))
                    {
                        zombie.TakeDamage(25);
                        DestroyBullet(bullet); // remove it so it only hits once
                        break;
                    }
                }
            }

            // Zombie vs player - checked once per frame, independent of bullets.
            // Player's invulnerability window stops this hitting every single frame.
            foreach (Zombie zombie in _waveManager.Zombies)
            {
                if (zombie.IsAlive && _player.IsAlive && zombie.CollidesWith(_player, ref collisionNormal))
                {
                    _player.TakeDamage(25);
                }
            }
            
            for (int i = 0; i < zombies.Count; i++)
            {
                for (int j = i + 1; j < zombies.Count; j++)
                {
                        zombies[i].PushAway(zombies[j]);
                        zombies[i].PushAwayPlayer( _player);
                }
            }
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin(transformMatrix:_camera.Transform, samplerState: SamplerState.PointClamp);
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
            
            _spriteBatch.DrawString(_font, "Player Health: " + _player.Health, new Vector2(10, 10), Color.White);
            _spriteBatch.DrawString(_font, "Wave: " + _waveManager.WaveNumber + "   Zombies left: " + _waveManager.ZombiesRemaining, new Vector2(10, 40), Color.White);
            if (!_waveManager.IsWaveInProgress)
                _spriteBatch.DrawString(_font, "Next wave in " + Math.Ceiling(_waveManager.TimeUntilNextWave), new Vector2(10, 70), Color.White);

            _spriteBatch.DrawString(_font, $"Ammo:{_player.gun._currentBullets}/ {_player.gun._capacity}", new Vector2(10, 300), Color.White);
            if (_player.gun.IsReloading)
            {
                _spriteBatch.DrawString(_font, "Reloading...", new Vector2(10, 100), Color.White);
            }
            else
            {
                _spriteBatch.DrawString(_font, "Press R to reload", new Vector2(10, 100), Color.White);
            }
            
            _spriteBatch.End();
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

        private void DestroyBullet(Bullet bullet)
        {
            _bullets.Remove(bullet);
            Game.Components.Remove(bullet);
            bullet.Dispose();
        }
    }
}
