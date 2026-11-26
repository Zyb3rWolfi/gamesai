using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace MGGameLibrary.Agent;

public abstract class SteeringBehaviour
{
    public abstract Vector2 CalculateSteeringForce(Agent agent);
}

public class SeekBehaviour : SteeringBehaviour
{
    public ITargetable TargetPosition { get; set; }
    public SeekBehaviour(ITargetable target)
    {
        TargetPosition = target;
    }

    public override Vector2 CalculateSteeringForce(Agent agent)
    {
        Vector2 offset = TargetPosition.TargetPosition - agent.Position;
        if (offset == Vector2.Zero)
        {
            return -agent.Velocity;
        }

        Vector2 desiredVelocity = Vector2.Normalize(offset) * agent.MaxSpeed;
        return desiredVelocity - agent.Velocity;
    }
}

public class TruncatedSumSteeringBehaviour : SteeringBehaviour
{
    private readonly List<SteeringBehaviour> _behaviours;
    private readonly float _maxForce;

    public TruncatedSumSteeringBehaviour(
        List<SteeringBehaviour> behaviours,
        float maxForce)
    {
        _behaviours = behaviours ?? throw new ArgumentException(nameof(behaviours));
        _maxForce = maxForce;
    }

    public override Vector2 CalculateSteeringForce(Agent agent)
    {
        Vector2 force = Vector2.Zero;

        foreach (SteeringBehaviour behaviour in _behaviours)
        {
            force += behaviour.CalculateSteeringForce(agent);
        }

        if (force.LengthSquared() > _maxForce * _maxForce)
        {
            force = Vector2.Normalize(force) * _maxForce;
        }

        return force;
    }
}