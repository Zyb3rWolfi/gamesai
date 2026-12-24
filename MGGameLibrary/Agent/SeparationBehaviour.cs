using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace MGGameLibrary.Agent;

/// <summary>
/// Steers an agent away from nearby neighbours so a group spreads out instead of stacking.
/// The push gets stronger the closer a neighbour is, and is zero at the edge of the radius.
/// </summary>
public class SeparationBehaviour : SteeringBehaviour
{
    private readonly Func<IEnumerable<Agent>> _neighbours;
    private readonly float _radius;
    private readonly float _weight;

    public SeparationBehaviour(Func<IEnumerable<Agent>> neighbours, float radius, float weight = 1.5f)
    {
        _neighbours = neighbours ?? throw new ArgumentNullException(nameof(neighbours));
        _radius = radius;
        _weight = weight;
    }

    public override Vector2 CalculateSteeringForce(Agent agent)
    {
        Vector2 force = Vector2.Zero;

        foreach (Agent other in _neighbours())
        {
            if (other == null || other == agent) continue;

            Vector2 away = agent.Position - other.Position;
            float distance = away.Length();
            if (distance >= _radius) continue;

            // Exactly on top of each other: pick any direction to break the tie
            if (distance < 0.001f)
                away = new Vector2(Random.Shared.NextSingle() - 0.5f, Random.Shared.NextSingle() - 0.5f);

            // 1 when touching, 0 at the edge of the radius
            float strength = 1f - distance / _radius;
            force += Vector2.Normalize(away) * agent.MaxSpeed * strength;
        }

        return force * _weight;
    }
}
