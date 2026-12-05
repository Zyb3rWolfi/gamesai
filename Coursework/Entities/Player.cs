using MGGameLibrary;
using MGGameLibrary.Agent;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Coursework
{
    internal class Player : Entity, ITargetable
    {
        private float _speed = 5f;
        public Gun gun;

        // Zombies chase the player's centre
        public Vector2 TargetPosition
        {
            get => Centre;
            set => Position = value - Size.ToVector2() / 2f;
        }

        public Player(Texture2D texture, Game game) : base(game, texture, new Vector2(100, 100), new Point(100, 100))
        {
            gun = new Gun(Bounds, game);
            InvulnerabilityTime = 1f; // one hit per second while a zombie is touching you
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();
            Vector2 movement = Vector2.Zero;

            if (keyboard.IsKeyDown(Keys.A)) movement.X -= 1;
            if (keyboard.IsKeyDown(Keys.D)) movement.X += 1;
            if (keyboard.IsKeyDown(Keys.W)) movement.Y -= 1;
            if (keyboard.IsKeyDown(Keys.S)) movement.Y += 1;

            Position += movement * _speed;

            // Flip the sprite to face the direction of horizontal movement
            if (movement.X < 0) _spriteEffects = SpriteEffects.FlipHorizontally;
            else if (movement.X > 0) _spriteEffects = SpriteEffects.None;

            gun.Bounds = Bounds;

            base.Update(gameTime);
        }
    }
}
