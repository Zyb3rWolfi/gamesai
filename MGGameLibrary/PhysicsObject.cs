using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;

namespace MGGameLibrary;

public class PhysicsObject : GameComponent
{
    public float _mass;
    private Vector2 _position;
    private Vector2 _previousPosition;
    private Vector2 _velocity;
    private Vector2 _force;
    
    public Vector2 Position
    {
        get => _position;
        set => _position = value;
    }
    public Vector2 Velocity
    {
        get => _velocity;
        set => _velocity = value;
    }
    
    
    public PhysicsObject(Game game, float mass, Vector2 position) : base(game)
    {
        _mass = mass;
        _position = position;
    }
    
    public void ApplyForce(Vector2 force)
    {
        _force += force;
    }

    public virtual void Update(float deltaTime)
    {
        _previousPosition = _position;
        // a = F/m
        Vector2 acceleration = _force / _mass;
        // v = v0 + at
        _velocity += acceleration * deltaTime;
        // s = s0 + vt
        _position += _velocity * deltaTime;
        // Reset force for next frame
        _force = Vector2.Zero;
    }
    public void RevertToPreviousPosition()
    {
        _position = _previousPosition;
    }

    public void SetPosition(Vector2 position)
    {
        _position = position;
    }

    public void ApplyGravity()
    {
        const float GRAVITY = 10f;
        _force += new Vector2(0, GRAVITY*_mass);
    }
    
    public void ApplyImpulse(Vector2 changeInVelocity)
    {
        _velocity += changeInVelocity;
    }

    public void GravityChange(float gravity)
    {
        _force += new Vector2(0, gravity * _mass);
    }
}