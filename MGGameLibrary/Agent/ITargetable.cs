using Microsoft.Xna.Framework;

namespace MGGameLibrary.Agent;

public interface ITargetable
{
    Vector2 TargetPosition { get; set; }
}

public class SimpleTargetable : ITargetable
{
    public Vector2 TargetPosition { get; set; }

    public SimpleTargetable(Vector2 position)
    {
        TargetPosition = position; 
    }
}