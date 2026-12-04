using Microsoft.Xna.Framework;

namespace MGGameLibrary
{
    public class NavMeshNode
    {
        public Rectangle Bounds { get; }
        public Color Colour { get; }
        public Vector2 Centre => Bounds.Center.ToVector2();

        public NavMeshNode(Rectangle bounds, Color colour)
        {
            Bounds = bounds;
            Colour = colour;
        }
    }
}
