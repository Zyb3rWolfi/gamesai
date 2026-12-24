using System;
using MGGameLibrary;
using MGGameLibrary.Agent;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Coursework
{
    internal class Player : Entity, ITargetable
    {
        
        // MOVEMENT VARIABLES
        private Vector2 _velocity = Vector2.Zero;
        private float _speed = 5f;
        private float _maxSpeed = 300f;
        private float _acceleration = 20f;
        private float _deceleration = 18f;
        
        // OTHER VARIABLES
        public Gun gun;
        private readonly LevelMap _map;
            
        // Zombies chase the player's centre
        public Vector2 TargetPosition
        {
            get => Centre;
            set => Position = value - Size.ToVector2() / 2f;
        }
        
        // HITBOX
        public override Shape Shape => new Circle(Centre, 25f);                                     

        public Player(Texture2D texture,LevelMap map ,Game game) : base(game, texture, new Vector2(100, 100), new Point(100, 100))
        {
            gun = new Gun(Bounds, game);
            InvulnerabilityTime = 1f; // one hit per second while a zombie is touching you
            _map = map;
        }


        public override void Update(GameTime gameTime)
        {
            // MOVEMENT
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            KeyboardState keyboard = Keyboard.GetState();
            Vector2 movement = Vector2.Zero;
            
            if (keyboard.IsKeyDown(Keys.A)) movement.X -= 1;
            if (keyboard.IsKeyDown(Keys.D)) movement.X += 1;
            if (keyboard.IsKeyDown(Keys.W)) movement.Y -= 1;
            if (keyboard.IsKeyDown(Keys.S)) movement.Y += 1;
            
            // Normalizing and lerping the velocity to make it more smoother and satisfying.`
            if(movement != Vector2.Zero) movement.Normalize();
            Vector2 targetVelocity = movement * _maxSpeed;
            float rate = movement != Vector2.Zero ? _acceleration : _deceleration;
            _velocity = Vector2.Lerp(_velocity, targetVelocity, 1f - MathF.Exp(-rate * dt));


            Position.X += _velocity.X * dt;
            if (HitWall()) { Position.X -= _velocity.X * dt; _velocity.X = 0; }

            Position.Y += _velocity.Y * dt;
            if (HitWall()) { Position.Y -= _velocity.Y * dt; _velocity.Y = 0; }

            // Flip the sprite to face the direction of horizontal movement
            if (movement.X < 0) _spriteEffects = SpriteEffects.FlipHorizontally;
            else if (movement.X > 0) _spriteEffects = SpriteEffects.None;

            gun.Bounds = Bounds;
            

            base.Update(gameTime);
        }

        private bool HitWall()
        {
            Vector2 normal = Vector2.Zero;
            foreach(Obstacle o in _map.Obstacles)
            {
                if (o.CollidesWith(this )) return true;
            }

            foreach (Barricade b in _map.Barricades)
            {
                if (!b.isBroken && b.CollidesWith(this, ref normal)) return true;
            }
            return false;
        }
    }
}
