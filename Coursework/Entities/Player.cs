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
        private float MoveForce = 2500f;
        private float Drag = 10f;
        PhysicsObject _physicsObject;
        public Gun gun;
        private readonly LevelMap _map;
            
        // Zombies chase the player's centre
        public Vector2 TargetPosition
        {
            get => Centre;
            set => Position = value - Size.ToVector2() / 2f;
        }
        
        public override Shape Shape => new Circle(Centre, 25f); // 50px wide hitbox; sprite stays 100x100                                         

        public Player(Texture2D texture,LevelMap map ,Game game) : base(game, texture, new Vector2(100, 100), new Point(100, 100))
        {
            gun = new Gun(Bounds, game);
            InvulnerabilityTime = 1f; // one hit per second while a zombie is touching you
            _map = map;
            _physicsObject = new PhysicsObject(game, 1, Position);
        }


        public override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();
            Vector2 movement = Vector2.Zero;

            if (keyboard.IsKeyDown(Keys.A)) movement.X -= 1;
            if (keyboard.IsKeyDown(Keys.D)) movement.X += 1;
            if (keyboard.IsKeyDown(Keys.W)) movement.Y -= 1;
            if (keyboard.IsKeyDown(Keys.S)) movement.Y += 1;

            _physicsObject.Position = Position;
            _physicsObject.ApplyForce(movement * MoveForce);
            _physicsObject.ApplyForce(-_physicsObject.Velocity * Drag * _physicsObject._mass);
            _physicsObject.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

            Vector2 oldPosition = Position;
            Vector2 newPosition = _physicsObject.Position;
            Vector2 velocity = _physicsObject.Velocity;
            

            Position.X = newPosition.X;
            if (HitWall()) {Position.X = oldPosition.X; velocity.X = 0;}

            Position.Y = newPosition.Y;
            if (HitWall()) {Position.Y = oldPosition.Y; velocity.Y = 0;}
            
            _physicsObject.Velocity = velocity;
            _physicsObject.Position = Position;
            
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
