using MGGameLibrary;
using Microsoft.Xna.Framework;
using System;

namespace Coursework;

public class BreakInState : IState
{
    private readonly Zombie _zombie;
    public Barricade Target { get; private set; }

    public BreakInState(Zombie zombie) => _zombie = zombie;

    public void OnEnter() => Target = _zombie.Map.NearestBarricade(_zombie.Centre);
    public void OnExit() { }

    public void OnUpdate(float seconds)
    {
        if (Target != null)
            _zombie.MoveTo(Target.Bounds.Center.ToVector2(), seconds);
        // When it touches the barricade, Zombie.Update's smash code takes over
    }
}

public class PatrolState : IState
{
    private readonly Zombie _zombie;
    private Vector2 _point;

    public PatrolState(Zombie zombie) => _zombie = zombie;

    public void OnEnter() => PickNewPoint();
    public void OnExit() { }

    public void OnUpdate(float seconds)
    {
        if (_zombie.HasReached(_point)) PickNewPoint();
        _zombie.MoveTo(_point, seconds);
    }

    private void PickNewPoint()
    {
        var points = _zombie.Map.PatrolPoints;
        if (points.Count == 0)
        {
            _point = _zombie.Centre; // no 'L' tiles in the map: stand still
            return;
        }
        _point = points[Random.Shared.Next(points.Count)];
    }
}

public class ChaseState : IState
{
    private readonly Zombie _zombie;
    public Timer LostSightTimer { get; } = new Timer(3f);   // your lab Timer

    public ChaseState(Zombie zombie) => _zombie = zombie;

    public void OnEnter() => LostSightTimer.Start();
    public void OnExit() { }

    public void OnUpdate(float seconds)
    {
        // Seeing the player keeps resetting the countdown; out of sight, it runs down
        if (_zombie.CanSeePlayer()) LostSightTimer.Start();
        else LostSightTimer.Update(seconds);

        _zombie.MoveTo(_zombie.Target.TargetPosition, seconds);
    }
}