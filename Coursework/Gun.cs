using System;
using System.Collections.Generic;
using MGGameLibrary;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Coursework;

public class Gun : GameComponent
{
    public Rectangle Bounds;
    public Gun(Rectangle bounds,Game game) : base(game)
    {
        Bounds = bounds;
    }
    
    public Bullet FireBullet(Vector2 mousePosition)
    {
        Bullet bullet = new Bullet(
            new Vector2(Bounds.Center.X, Bounds.Top),
            mousePosition,
            Game);
        
        return bullet;
    }
}

public class Bullet : GameComponent, ICollidable
{
    public Vector2 Position;
    public Vector2 Velocity;
    private float _speed = 500f;
    
    
    public Bullet(Vector2 position, Vector2 targetMousePosition, Game game) : base(game)
    {
        Position = position;

        Vector2 direction = targetMousePosition - position;
        if (direction != Vector2.Zero)
        {
            direction.Normalize();
        }

        Velocity = direction * _speed; // Locked in for the bullet's lifetime
    }
    
    public Rectangle bounds
    {
        get => new Rectangle((int)Position.X, (int)Position.Y, 50, 50);
    }

    public Shape Shape => new Circle(Position, 25);

    public override void Update(GameTime gameTime)
    {

        Position += (float)gameTime.ElapsedGameTime.TotalSeconds * Velocity;
    }
    
    public bool CollidesWith(ICollidable other)
    {
        Vector2 collisionNormal = Vector2.Zero;
        return CollidesWith(other, ref collisionNormal);
    }

    public bool CollidesWith(ICollidable other, ref Vector2 collisionNormal)
    {
        return Shape.Intersects(other.Shape, ref collisionNormal);
    }
}