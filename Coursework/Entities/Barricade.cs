using MGGameLibrary;
using MGGameLibrary.Shapes;
using System;
using MGGameLibrary;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;

namespace Coursework;

public class Barricade : ICollidable
{
    public Rectangle Bounds { get; }
    public int MaxHealth = 100;
    public int Health;
    public bool isBroken => Health <= 0;

    public Barricade(Vector2 position, Point size)
    {
        Bounds = new Rectangle((int)position.X, (int)position.Y, size.X, size.Y);
        Health = MaxHealth;
    }


    public Shape Shape => new Square(Bounds.Location.ToVector2(), Bounds.Width);

    public bool CollidesWith(ICollidable other)
    {
        Vector2 normal = Vector2.Zero;
        return CollidesWith(other, ref normal);
    }
    
    public bool CollidesWith(ICollidable other, ref Vector2 normal)
        => Shape.Intersects(other.Shape, ref normal);

    public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
    public void Repair(int amount)     => Health = Math.Min(MaxHealth, Health + amount);
}