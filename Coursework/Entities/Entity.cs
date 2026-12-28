using System;
using MGGameLibrary;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Coursework;

public abstract class Entity : DrawableGameComponent, ICollidable
{
    public int Health;
    public int MaxHealth;

    // Top-left corner of the sprite, in screen space
    public Vector2 Position;
    public Point Size;

    public bool IsAlive => Health > 0;
    public Rectangle Bounds => new Rectangle(Position.ToPoint(), Size);
    public Vector2 Centre => Position + Size.ToVector2() / 2f;

    protected Texture2D _texture2D;
    protected SpriteBatch _spriteBatch;
    protected SpriteEffects _spriteEffects = SpriteEffects.None;

    protected Entity(Game game, Texture2D texture2D, Vector2 position, Point size, int maxHealth = 5000000) : base(game)
    {
        _texture2D = texture2D;
        _spriteBatch = new SpriteBatch(game.GraphicsDevice);
        Position = position;
        Size = size;
        Health = MaxHealth = maxHealth;
    }

    public virtual Shape Shape => new Circle(Centre, Size.X / 2f);

    public bool CollidesWith(ICollidable other, ref Vector2 collisionNormal) => Shape.Intersects(other.Shape, ref collisionNormal);

    // Seconds of invulnerability after taking a hit (0 = can be hit every frame)
    public float InvulnerabilityTime { get; set; } = 0f;
    private float _invulnerableTimer;
    public bool IsInvulnerable => _invulnerableTimer > 0;

    public virtual void TakeDamage(int amount)
    {
        if (!IsAlive || IsInvulnerable) return;
        Console.WriteLine($"Took {amount} damage");
        Health -= amount;
        _invulnerableTimer = InvulnerabilityTime;
        if (!IsAlive) OnDeath();
    }

    public override void Update(GameTime gameTime)
    {
        if (_invulnerableTimer > 0)
            _invulnerableTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        base.Update(gameTime);
    }

    protected virtual void OnDeath() { }

    public override void Draw(GameTime gameTime)
    {
        var camera = ((Game1)Game).Camera;
        _spriteBatch.Begin(transformMatrix: camera.Transform, samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_texture2D, Bounds, null, Color.White, 0f, Vector2.Zero, _spriteEffects, 0f);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
