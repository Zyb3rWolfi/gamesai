using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;

namespace MGGameLibrary
{
    // A class representing an obstacle in the game, which implements the ICollidable interface.
    public class Obstacle : ICollidable
    {
        private readonly Shape _shape;

        public Obstacle(Shape shape)
        {
            _shape = shape;
        }

        public Shape Shape => _shape;

        public bool CollidesWith(ICollidable other)
        {
            Vector2 collisionNormal = Vector2.Zero;
            return CollidesWith(other, ref collisionNormal);
        }

        public bool CollidesWith(ICollidable other, ref Vector2 collisionNormal)
        {
            return _shape.Intersects(other.Shape, ref collisionNormal);
        }
    }
}