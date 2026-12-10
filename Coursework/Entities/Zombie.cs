using System;
using System.Collections.Generic;
using MGGameLibrary.Agent;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Coursework;

public class Zombie : Entity
{
    private readonly Agent _agent;

    private readonly ITargetable _target;
    private readonly LevelMap _map;
    private readonly SimpleTargetable _waypoint;  
    private List<Vector2> _path = new List<Vector2>();
    private int _pathIndex;
    private float _attackeTimer;

    private float _repathTimer;
    private const float RepathInterval = 0.5f;
    private const float WaypointReachedDistance = LevelMap.TileSize / 2f;
    private const float MaxSteeringForce = 1200f;
    public List<Vector2> Path => _path;
    public int PathIndex => _pathIndex;
    public Zombie(Vector2 position, ITargetable target, Texture2D texture,LevelMap level, Game game)
        : base(game, texture, position, new Point(50, 50))
    {
        _target = target;
        _map = level;
        _waypoint = new SimpleTargetable(Centre);
        List<SteeringBehaviour> behaviours = new List<SteeringBehaviour>
        {
            new SeekBehaviour(_waypoint),
        };
        _repathTimer = Random.Shared.NextSingle() * RepathInterval;
        _agent = new Agent(Centre, 0, new TruncatedSumSteeringBehaviour(behaviours, MaxSteeringForce), game);
    }

    public float MaxSpeed
    {
        get => _agent.MaxSpeed;
        set => _agent.MaxSpeed = value;
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        Barricade blocking = _map.Barricades.Find(b => !b.isBroken && b.CollidesWith(this));
        if (blocking != null)
        {
            _attackeTimer -= dt;
            if (_attackeTimer <= 0f)
            {
                blocking.TakeDamage(10);
                _attackeTimer = 1f;
            }
            base.Update(gameTime);
            return;
        }
        
        _repathTimer -= dt;
        if (_repathTimer <= 0f)
        {
            _repathTimer = RepathInterval;
            _path = _map.FindPath(Centre, _target.TargetPosition);


            _pathIndex = Math.Min(2, Math.Max(0, _path.Count - 1));
        }

        if (_path.Count > 0)
        {

            while (_pathIndex < _path.Count - 1 && (
                   Vector2.Distance(Centre, _path[_pathIndex]) < WaypointReachedDistance ||
                   HasPassed(_path[_pathIndex], _path[_pathIndex + 1])))
            {
                _pathIndex++;
            }
            _waypoint.TargetPosition = _path[_pathIndex];
        }
        else
        {
            _waypoint.TargetPosition = _target.TargetPosition; 
        }
        
        _agent.Update(gameTime);
        Position = _agent.Position - Size.ToVector2() / 2f;

        if (_agent.Velocity.X < 0) _spriteEffects = SpriteEffects.FlipHorizontally;
        else if (_agent.Velocity.X > 0) _spriteEffects = SpriteEffects.None;

        base.Update(gameTime);
    }

    private bool HasPassed(Vector2 waypoint, Vector2 next)
    {
        return Vector2.Dot(Centre - waypoint, next - waypoint) > 0f;
    }

    protected override void OnDeath()
    {
        Game.Components.Remove(this);
    }
}
