using System;
using Microsoft.Xna.Framework;

namespace MGGameLibrary.Agent;

public class Agent : GameComponent
{
    private readonly PhysicsObject _physicsObject;
    SteeringBehaviour _steeringBehaviour;
    public float Heading;
    public float MaxSpeed { get; set; } = 100f;

    // Forward to the physics object so the agent's position/velocity actually change
    public Vector2 Position
    {
        get => _physicsObject.Position;
        set => _physicsObject.Position = value;
    }
    public Vector2 Velocity
    {
        get => _physicsObject.Velocity;
        set => _physicsObject.Velocity = value;
    }

    public Agent(Vector2 position, float heading, SteeringBehaviour steeringBehaviour, Game game) : base(game)
    {
        Heading = heading;
        _steeringBehaviour = steeringBehaviour;
        _physicsObject = new PhysicsObject(game, 1, position);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        Vector2 steeringForce = _steeringBehaviour.CalculateSteeringForce(this);
        _physicsObject.ApplyForce(steeringForce);
        _physicsObject.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

        if (Velocity.LengthSquared() > MaxSpeed * MaxSpeed)
        {
            Velocity = Vector2.Normalize(Velocity) * MaxSpeed;
        }
        
        AlignHeadingToVelocity();
        
    }
    
    public void AlignHeadingToVelocity()
    {
        if (Velocity.LengthSquared() > 0)
        {
            Heading = (float)Math.Atan2(Velocity.Y, Velocity.X) + MathF.PI / 2f;
        }
    }
}