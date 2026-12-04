using System;
using System.Collections.Generic;
using MGGameLibrary;
using MGGameLibrary.Agent;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Coursework
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _playerTexture;
        private Texture2D _bulletTexture;
        private Texture2D _wallTexture;
        private Texture2D _zombieTexture;
        Player Player;
        private List<Bullet> _bullets = new List<Bullet>();
        KeyboardState _previousKeyboardState;
        MouseState mouseState;
        Obstacle _obstacle;
        Agent _agent;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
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

            // Player must exist before the seek behaviour targets it
            Player = new Player(_playerTexture, this);
            Components.Add(Player);

            List<SteeringBehaviour> behaviours = new List<SteeringBehaviour>
            {
                new SeekBehaviour(Player),
            };
            _agent = new Agent(
                new Vector2(600, 300),
                0,
                new TruncatedSumSteeringBehaviour(behaviours, 305f),
                this);
            Components.Add(_agent);

            // TODO: use this.Content to load your game content here
        }
        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            
            KeyboardState currentKeyboardState = Keyboard.GetState();
            
            if (currentKeyboardState.IsKeyDown(Keys.Space) && !_previousKeyboardState.IsKeyDown(Keys.Space))
            {
                Vector2 mousePos = new Vector2(mouseState.X, mouseState.Y);
                Bullet bullet = Player.gun.FireBullet(mousePos);
                _bullets.Add(bullet);
                Components.Add(bullet);
            }
            
            _previousKeyboardState = currentKeyboardState;
            
            base.Update(gameTime);

            Vector2 collisionNormal = Vector2.Zero;
            
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                Bullet bullet = _bullets[i];
                if (_obstacle.CollidesWith(bullet, ref collisionNormal))
                {
                    Console.WriteLine("Collision!");
                    HandleDestroy(bullet, EventArgs.Empty);
                }
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            foreach (Bullet bullet in _bullets)
            {
                _spriteBatch.Draw(_bulletTexture, bullet.bounds, Color.White);
            }
            
            Rectangle rect = new Rectangle(100, 100, 150, 150);
            _spriteBatch.Draw(_wallTexture, rect, Color.White);
            _spriteBatch.Draw(_zombieTexture, new Rectangle((int)_agent.Position.X, (int)_agent.Position.Y, 150, 150), Color.White);
            
            _spriteBatch.End();
            base.Draw(gameTime);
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
