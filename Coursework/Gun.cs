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
    public float ReloadTime => 3f;
    public bool IsReloading { get; private set; }
    private float _reloadTimer;
    private float _fireRate = 0.2f;
    public int _capacity = 8;
    public int _currentBullets = 8;
    
    public Gun(Rectangle bounds,Game game) : base(game)
    {
        Bounds = bounds;
    }
    
    public Bullet FireBullet(Vector2 mousePosition)
    {
        if (IsReloading || _currentBullets <= 0) return null;
        
        _currentBullets--;
        // Spawn from the player's centre. Spawning at the sprite's top edge put the bullet
        // inside a wall when standing near one, so it was destroyed before it was ever drawn.
        // Bullet.Position is the sprite's top-left, so offset by half its 25px size
        // (the aim point too, so the shot still travels from the centre towards the mouse).
        Vector2 halfBullet = new Vector2(12.5f, 12.5f);
        Bullet bullet = new Bullet(
            Bounds.Center.ToVector2() - halfBullet,
            mousePosition - halfBullet,
            Game);
        
        return bullet;
    }

    // Begins a reload; ignored if already reloading or the magazine is full
    public void StartReload()
    {
        if (IsReloading || _currentBullets == _capacity) return;
        IsReloading = true;
        _reloadTimer = 0f;
    }

    public override void Update(GameTime gameTime)
    {
        if (IsReloading)
        {
            _reloadTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_reloadTimer >= ReloadTime)
            {
                _currentBullets = _capacity;
                IsReloading = false;
            }
        }
        base.Update(gameTime);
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
        get => new Rectangle((int)Position.X, (int)Position.Y, 25, 25);
    }

    // Position is the top-left of the 25x25 sprite, so centre the circle on the sprite
    public Shape Shape => new Circle(Position + new Vector2(12.5f, 12.5f), 12.5f);

    public override void Update(GameTime gameTime)
    {

        Position += (float)gameTime.ElapsedGameTime.TotalSeconds * Velocity;
    }
    
    // Only answers "are we touching?" - what happens on a hit is decided in GameState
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