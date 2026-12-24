using Microsoft.Xna.Framework;
using System;

namespace MGGameLibrary.Shapes
{
    // An abstract base class representing a geometric shape in the game.
    public abstract class Shape
    {
        protected Rectangle Bounds { get; private set; }

        public virtual Vector2 Position
        {
            get => new Vector2(Bounds.X, Bounds.Y);
            set => SetBounds(new Rectangle(
                (int)value.X,
                (int)value.Y,
                Bounds.Width,
                Bounds.Height));
        }

        // The center point of the shape, calculated from its bounds.
        public Vector2 Centre => new Vector2(
            Bounds.X + Bounds.Width / 2f,
            Bounds.Y + Bounds.Height / 2f);

        public float Radius => Math.Min(Bounds.Width, Bounds.Height) / 2f;

        protected Shape(Vector2 position)
        {
            Bounds = new Rectangle((int)position.X, (int)position.Y, 0, 0);
        }

        // An abstract method to determine if a point is inside the shape.
        public void SetBounds(Rectangle bounds)
        {
            Bounds = bounds;
        }

        // Abstract methods for intersection checks with other shapes.
        public abstract bool IsInside(Point point);
        public abstract bool Intersects(Shape other, ref Vector2 collisionNormal);
        public abstract bool IntersectsCircle(Circle other, ref Vector2 collisionNormal);
        public abstract bool IntersectsSquare(Square other, ref Vector2 collisionNormal);
        public abstract bool IntersectsTriangle(Triangle other, ref Vector2 collisionNormal);
        public abstract bool IntersectLineSegment(LineSegment line, ref Vector2 collisionNormal);

        public static bool Intersects(Circle c1, Circle c2)
        {
            Vector2 collisionNormal = Vector2.Zero;
            return Intersects(c1, c2, ref collisionNormal);
        }

        public static bool Intersects(Circle c1, Circle c2, ref Vector2 collisionNormal)
        {
            Vector2 diff  = c1.Centre - c2.Centre; // Difference between the two circles
            float distance = diff.Length(); // How far apart they are
            float radiusSum = c1.Radius + c2.Radius; // how far they are supposed to be apart

            if (distance >= radiusSum)
            {
                collisionNormal = Vector2.Zero;
                return false;
            }
            
            float depth = radiusSum - distance; // How much they overlap
            Vector2 direction = distance > 0.0001f ? diff / distance : -Vector2.UnitY;
            
            collisionNormal = direction * depth; // The normal of the collision
            return true;
        }

        public static bool Intersects(LineSegment line, Circle circle)
        {
            Vector2 lineDirection = line.End - line.Start;
            float lengthSquared = lineDirection.LengthSquared();

            Vector2 closestPoint;
            if (lengthSquared <= float.Epsilon)
            {
                closestPoint = line.Start;
            }
            else
            {
                Vector2 toCircle = circle.Centre - line.Start;
                float t = Vector2.Dot(toCircle, lineDirection) / lengthSquared;
                t = MathHelper.Clamp(t, 0f, 1f);
                closestPoint = line.Start + t * lineDirection;
            }

            float distanceSquared = Vector2.DistanceSquared(closestPoint, circle.Centre);
            return distanceSquared <= circle.Radius * circle.Radius;
        }

        // for future labs where i would implement collision with more shapes but for now i will just throw an exception if the intersection is not implemented
        protected static NotImplementedException UnsupportedIntersection(Shape first, Shape second)
        {
            return new NotImplementedException(
                $"Intersection between {first.GetType().Name} and {second.GetType().Name} is not implemented.");
        }
    }

    // A class representing a triangle shape in the game.
    public class Triangle : Shape
    {
        public override Vector2 Position
        {
            get => new Vector2(Bounds.X, Bounds.Y);
            set => SetBounds(new Rectangle(
                (int)value.X,
                (int)value.Y,
                Bounds.Width,
                Bounds.Height));
        }

        public Triangle(Vector2 size) : base(size)
        {
        }

        // An override of the IsInside method to determine if a point is inside the triangle.
        public override bool IsInside(Point point)
        {
            var p = new Vector2(point.X, point.Y);
            var top = new Vector2(Bounds.X + Bounds.Width / 2f, Bounds.Y);
            var bottomLeft = new Vector2(Bounds.X, Bounds.Y + Bounds.Height);
            var bottomRight = new Vector2(Bounds.X + Bounds.Width, Bounds.Y + Bounds.Height);

            static float Sign(Vector2 p1, Vector2 p2, Vector2 p3)
            {
                return (p1.X - p3.X) * (p2.Y - p3.Y) - (p2.X - p3.X) * (p1.Y - p3.Y);
            }

            float d1 = Sign(p, top, bottomLeft);
            float d2 = Sign(p, bottomLeft, bottomRight);
            float d3 = Sign(p, bottomRight, top);

            bool hasNeg = d1 < 0 || d2 < 0 || d3 < 0;
            bool hasPos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(hasNeg && hasPos);
        }

        public override bool Intersects(Shape other, ref Vector2 collisionNormal) => other.IntersectsTriangle(this, ref collisionNormal);

        // FUTURE USE
        public override bool IntersectsCircle(Circle other, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, other); 
        public override bool IntersectsSquare(Square other, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, other);
        public override bool IntersectsTriangle(Triangle other, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, other); 

        public override bool IntersectLineSegment(LineSegment line, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, line);
    }

    // A class representing a circle shape in the game.
    public class Circle : Shape
    {
        public override Vector2 Position
        {
            get => Centre;
            set
            {
                int diameter = (int)(Radius * 2);
                SetBounds(new Rectangle(
                    (int)(value.X - Radius),
                    (int)(value.Y - Radius),
                    diameter,
                    diameter));
            }
        }

        public Circle(Vector2 size) : base(size)
        {
        }

        public Circle(Vector2 centre, float radius) : base(centre)
        {
            int diameter = (int)(radius * 2);
            SetBounds(new Rectangle(
                (int)(centre.X - radius),
                (int)(centre.Y - radius),
                diameter,
                diameter));
        }

        // An override of the IsInside method to determine if a point is inside the circle.
        public override bool IsInside(Point point)
        {
            float dx = point.X - Centre.X;
            float dy = point.Y - Centre.Y;
            return dx * dx + dy * dy <= Radius * Radius;
        }

        // If the other shape is a circle, we can check for intersection using the static Intersects method.
        public override bool Intersects(Shape other, ref Vector2 collisionNormal) => other.IntersectsCircle(this, ref collisionNormal);
        public override bool IntersectsCircle(Circle other, ref Vector2 collisionNormal) => Intersects(other, this, ref collisionNormal);


        public override bool IntersectsSquare(Square other, ref Vector2 collisionNormal)
        {
            bool hit = other.IntersectsCircle(this, ref collisionNormal);
            collisionNormal = -collisionNormal;
            return hit;
        }
        public override bool IntersectsTriangle(Triangle other, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, other);
        public override bool IntersectLineSegment(LineSegment line, ref Vector2 collisionNormal) => line.IntersectsCircle(this, ref collisionNormal);
    }

    // A class representing a square shape in the game.
    public class Square : Shape
    {
        public override Vector2 Position
        {
            get => new Vector2(Bounds.X, Bounds.Y);
            set => SetBounds(new Rectangle(
                (int)value.X,
                (int)value.Y,
                Bounds.Width,
                Bounds.Height));
        }
        public float Size => Bounds.Width;

        public Square(Vector2 position) : this(position, 0)
        {
        }

        public Square(Vector2 position, float size) : base(position)
        {
            SetBounds(new Rectangle(
                (int)position.X,
                (int)position.Y,
                (int)size,
                (int)size));
        }

        public override bool IsInside(Point point)
        {
            return Bounds.Contains(point);
        }

        // If the other shape is a square, we can check for intersection using the bounding rectangles.
        public override bool Intersects(Shape other, ref Vector2 collisionNormal) => other.IntersectsSquare(this, ref collisionNormal);

        public override bool IntersectsCircle(Circle other, ref Vector2 collisionNormal)
        {
            // Closest point on the box to the circle's centre
            float closestX = Math.Clamp(other.Centre.X, Position.X, Position.X + Size);
            float closestY = Math.Clamp(other.Centre.Y, Position.Y, Position.Y + Size);
            Vector2 difference = other.Centre - new Vector2(closestX, closestY);
            float distance = difference.Length();

            // Centre is OUTSIDE the box (normal case)
            if (distance > 0.0001f)
            {
                if (distance >= other.Radius)                 // closest point is out of reach
                {
                    collisionNormal = Vector2.Zero;
                    return false;
                }

                float depth = other.Radius - distance;
                collisionNormal = difference / distance * depth;   // push circle away from the box
                return true;
            }

            // Centre is INSIDE the box: push out through the nearest edge
            float toLeft   = other.Centre.X - Position.X;
            float toRight  = Position.X + Size - other.Centre.X;
            float toTop    = other.Centre.Y - Position.Y;
            float toBottom = Position.Y + Size - other.Centre.Y;
            float nearest  = Math.Min(Math.Min(toLeft, toRight), Math.Min(toTop, toBottom));

            if (nearest == toLeft)        collisionNormal = new Vector2(-(toLeft + other.Radius), 0);
            else if (nearest == toRight)  collisionNormal = new Vector2(  toRight + other.Radius, 0);
            else if (nearest == toTop)    collisionNormal = new Vector2(0, -(toTop + other.Radius));
            else                          collisionNormal = new Vector2(0,   toBottom + other.Radius);

            return true;
        }
        
        public override bool IntersectsSquare(Square other, ref Vector2 collisionNormal)
        {
            Vector2 delta = other.Centre - Centre; // From the box towards the centre
            float halfSum = (Size + other.Size) / 2f; // Centre distance when touching
            
            float overlapX = halfSum - Math.Abs(delta.X);
            float overlapY = halfSum - Math.Abs(delta.Y);

            if (overlapX <= 0f || overlapY <= 0f)
            {
                collisionNormal = Vector2.Zero;
                return false;
            }

            if (overlapX < overlapY)                        // X is the shorter way out
                collisionNormal = new Vector2(delta.X >= 0 ? overlapX : -overlapX, 0);
            else                                            // Y is the shorter way out
                collisionNormal = new Vector2(0, delta.Y >= 0 ? overlapY : -overlapY);

            return true;  
        }
        public override bool IntersectsTriangle(Triangle other, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, other);
        public override bool IntersectLineSegment(LineSegment line, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, line);
    }

    public class LineSegment : Shape
    {
        public Vector2 Start { get { return Position; } set { Position = value; } }
        public Vector2 End { get; set; }
        public LineSegment(Vector2 start, Vector2 end) : base(start)
        {
            End = end;
        }

        public override bool IsInside(Point point) => false;
        public override bool Intersects(Shape other, ref Vector2 collisionNormal) => other.IntersectLineSegment(this, ref collisionNormal);
        public override bool IntersectsCircle(Circle other, ref Vector2 collisionNormal)
        {
            Vector2 lineDirection = End - Start;
            float lengthSquared = lineDirection.LengthSquared();

            Vector2 closestPoint;
            if (lengthSquared <= float.Epsilon)
            {
                closestPoint = Start;
            }
            else
            {
                float t = Vector2.Dot(other.Centre - Start, lineDirection) / lengthSquared;
                t = MathHelper.Clamp(t, 0f, 1f);
                closestPoint = Start + t * lineDirection;
            }

            Vector2 difference = other.Centre - closestPoint;
            bool intersects = difference.LengthSquared() <= other.Radius * other.Radius;

            collisionNormal = intersects && difference.LengthSquared() > float.Epsilon
                ? Vector2.Normalize(difference)
                : intersects ? Vector2.UnitY : Vector2.Zero;

            return intersects;
        }
        public override bool IntersectsSquare(Square other, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, other);
        public override bool IntersectsTriangle(Triangle other, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, other);
        public override bool IntersectLineSegment(LineSegment line, ref Vector2 collisionNormal) => throw UnsupportedIntersection(this, line);
    }
}