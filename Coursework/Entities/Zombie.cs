using System;
using System.Collections.Generic;
using System.Linq;
using MGGameLibrary;
using MGGameLibrary.Agent;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Coursework;

public class Zombie : Entity
{
    private readonly Agent _agent;
    private readonly FiniteStateMachine<IState, IStateTransition> _fsm;
    private Vector2 _destination;
    public string StateName => _fsm.CurrentState.GetType().Name;
    public const float SightRange = 350f;
    
    private readonly ITargetable _target;
    private readonly LevelMap _map;
    private readonly List<Zombie> _allZombies;
    private readonly SimpleTargetable _waypoint;  
    private List<Vector2> _path = new List<Vector2>();
    private int _pathIndex;
    private float _attackeTimer;

    private float _repathTimer;
    private const float RepathInterval = 0.5f;
    private const float WaypointReachedDistance = LevelMap.TileSize / 2f;
    private const float MaxSteeringForce = 1200f;
    private const float SeparationRadius = 70f;  // zombies are 50px wide
    private const float SeparationWeight = 3f;   // higher = stronger push apart
    
    public LevelMap Map => _map;
    public Agent Agent => _agent;
    public ITargetable Target => _target;
    
    public List<Vector2> Path => _path;
    public int PathIndex => _pathIndex;
    public Zombie(Vector2 position, ITargetable target, Texture2D texture,LevelMap level, List<Zombie> allZombies, Game game)
        : base(game, texture, position, new Point(50, 50))
    {
        _target = target;
        _map = level;
        _allZombies = allZombies;
        _waypoint = new SimpleTargetable(Centre);
        List<SteeringBehaviour> behaviours = new List<SteeringBehaviour>
        {
            new SeekBehaviour(_waypoint),
            new SeparationBehaviour(() => allZombies.Select(z => z.Agent), SeparationRadius, SeparationWeight),
        };
        _repathTimer = Random.Shared.NextSingle() * RepathInterval;
        _agent = new Agent(Centre, 0, new TruncatedSumSteeringBehaviour(behaviours, MaxSteeringForce), game);
        
        var breakIn = new BreakInState(this);
        var patrol  = new PatrolState(this);
        var chase   = new ChaseState(this);

        var graph = new SparseGraph<IState, IStateTransition>();
        graph.AddEdge(breakIn, new KeyPressTransition.ConditionTransition(() => breakIn.Target == null || breakIn.Target.isBroken), patrol);
        graph.AddEdge(breakIn, new KeyPressTransition.ConditionTransition(CanSeePlayer), chase);
        graph.AddEdge(patrol,  new KeyPressTransition.ConditionTransition(CanSeePlayer), chase);
        graph.AddEdge(chase,   new TimedTransition(chase.LostSightTimer), patrol);

        _fsm = new FiniteStateMachine<IState, IStateTransition>(graph, breakIn);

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
        
        _fsm.Update(dt);                    

        _agent.Update(gameTime);
        
        Position = _agent.Position - Size.ToVector2() / 2f;
        Vector2 velocity = _agent.Velocity;
        ResolveWalls(ref velocity);
        
        _agent.Position = Centre;
        _agent.Velocity = velocity;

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

    public bool CanSeePlayer()
    {
        return Vector2.Distance(Centre, _target.TargetPosition) < SightRange &&
               _map.HasLineOfSight(Centre, _target.TargetPosition);
    }
    
    public bool HasReached(Vector2 point) => Vector2.Distance(Centre, point) < LevelMap.TileSize / 2f;

    public void MoveTo(Vector2 destination, float dt)
    {
        _repathTimer -= dt;
        if (_repathTimer <= 0f || Vector2.Distance(destination, _destination) > LevelMap.TileSize)
        {
            _repathTimer = RepathInterval;
            _destination = destination;
            _path = _map.FindPath(Centre, destination);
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
            _waypoint.TargetPosition = destination;
        }
    }
    
    
    private void ResolveWalls(ref Vector2 velocity)
    {
        // Twice: in a corner, pushing out of one wall tile can push you into the next one
        for (int i = 0; i < 2; i++)
        {
            foreach (Obstacle wall in _map.Obstacles)
                PushOut(wall, ref velocity);
        }
    }

    private void PushOut(ICollidable solid, ref Vector2 velocity)
    {
        Vector2 mtv = Vector2.Zero;
        if (!CollidesWith(solid, ref mtv) || mtv == Vector2.Zero) return;   // THIS first → mtv moves the player

        Position += mtv;                               // out of the wall

        Vector2 n = Vector2.Normalize(mtv);            // points from wall towards player
        float into = Vector2.Dot(velocity, n);         // negative = moving into the wall
        if (into < 0) velocity -= into * n;            // remove only that part → slide along it
    }

    public void PushAway(Zombie other)
    {
        // Getting the mtv
        Vector2 mtv = Position - other.Position;
        
        // A quick collision check to see if they are colliding
        if (!CollidesWith(other, ref mtv) || mtv == Vector2.Zero) return;   
        
        // The normal aka the direction 
        Vector2 n = Vector2.Normalize(mtv);
        
        // Relative velocity of the two agents.
        Vector2 vRel = _agent.Velocity - other._agent.Velocity;
        
        // How much they are approaching each other.
        float approach = Vector2.Dot(vRel, n);
        
        // If they are approaching each other, push them away.
        float change = approach * 0.5f;
        if (approach < 0)
        {
            _agent.Velocity -= n * change;
            other._agent.Velocity += n * change;

        }
    }

    public void PushAwayPlayer(Player player)
    {
        Vector2 mtv = Position - player.Position;
        
        if (!CollidesWith(player, ref mtv) || mtv == Vector2.Zero) return;
        
        Vector2 n = Vector2.Normalize(mtv);
        float approach = Vector2.Dot(_agent.Velocity, n);
        
        if (approach < 0)
        {
            _agent.Velocity -= n * approach * 0.5f;
        }
    }
}
