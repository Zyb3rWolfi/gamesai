using System.Collections.Generic;
using MGGameLibrary.Agent;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Coursework;

public class Zombie : Entity
{
    // The agent works in centre coordinates; Entity.Position stays the sprite's top-left
    private readonly Agent _agent;

    public Zombie(Vector2 position, ITargetable target, Texture2D texture, Game game)
        : base(game, texture, position, new Point(50, 50))
    {
        List<SteeringBehaviour> behaviours = new List<SteeringBehaviour>
        {
            new SeekBehaviour(target),
        };
        _agent = new Agent(Centre, 0, new TruncatedSumSteeringBehaviour(behaviours, 305f), game);
    }

    public float MaxSpeed
    {
        get => _agent.MaxSpeed;
        set => _agent.MaxSpeed = value;
    }

    public override void Update(GameTime gameTime)
    {
        // Zombie owns its agent, so update it here rather than adding it to Components
        _agent.Update(gameTime);
        Position = _agent.Position - Size.ToVector2() / 2f;

        // Face the direction of travel
        if (_agent.Velocity.X < 0) _spriteEffects = SpriteEffects.FlipHorizontally;
        else if (_agent.Velocity.X > 0) _spriteEffects = SpriteEffects.None;

        base.Update(gameTime);
    }

    protected override void OnDeath()
    {
        Game.Components.Remove(this);
    }
}
