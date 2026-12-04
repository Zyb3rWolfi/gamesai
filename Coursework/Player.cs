using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MGGameLibrary.Agent;
using Microsoft.Xna.Framework.Graphics;

namespace Coursework
{
    internal class Player : DrawableGameComponent, ITargetable
    {
        private int _previousX;
        private bool _facingLeft;
        
        Texture2D _playerTexture;
        SpriteBatch _spriteBatch;
        private int _speed = 5;
        private float _health = 100;
        public Gun gun;
        
        public Vector2 TargetPosition { get; set; }
        
        Rectangle _rectangle;
        public Rectangle Rectangle { get { return _rectangle; } }

        public Player(Texture2D texture,Game game) : base(game)
        {
            _spriteBatch = new SpriteBatch(game.GraphicsDevice);
            _playerTexture = texture;
            _rectangle = new Rectangle(100, 100, 150, 150);
            gun = new Gun(_rectangle,game);
            TargetPosition = new Vector2(_rectangle.X, _rectangle.Y);
        }

        void Move(int x, int y)
        {
            _rectangle.X += x;
            _rectangle.Y += y;
        }

        public override void Update(GameTime gameTime)
        {
            gun.Bounds = _rectangle;
            
            if (Keyboard.GetState().IsKeyDown(Keys.A))
            {
                Move(-1 * _speed, 0);
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D))
            {
                Move(1 * _speed, 0);
            }
            if (Keyboard.GetState().IsKeyDown(Keys.W))
            {
                Move(0, -1 * _speed);
            }
            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                Move(0, 1 * _speed);
            }

            if (_rectangle.X < _previousX)
            {
                _facingLeft = true;
            } else if (_rectangle.X > _previousX)
            {
                _facingLeft = false;
            }
            
            _previousX = _rectangle.X;

            // Keep the seek target in sync with where the player actually is
            TargetPosition = new Vector2(_rectangle.X, _rectangle.Y);

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            SpriteEffects flipEffect = _facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;            _spriteBatch.Begin();
            
            _spriteBatch.Draw(
                _playerTexture,
                _rectangle,
                null,    
                Color.White, 
                0f,        
                Vector2.Zero,
                flipEffect,      
                0f            
            );
            
            _spriteBatch.End();

            base.Draw(gameTime);
            
        }
    }
}
