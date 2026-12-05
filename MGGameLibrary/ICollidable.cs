using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;

namespace MGGameLibrary
{
    
    // An interface representing a collidable object in the game.
    public interface ICollidable
    {
        Shape Shape { get; }
        // A method to check for collision with another ICollidable object.
        bool CollidesWith(ICollidable other)
        {
            Vector2 collisionNormal = Vector2.Zero;
            return CollidesWith(other, ref collisionNormal);
        }

        // A method to check for collision with another ICollidable object, providing a collision normal vector if a collision occurs.
        bool CollidesWith(ICollidable other, ref Vector2 collisionNormal);
    }
}
