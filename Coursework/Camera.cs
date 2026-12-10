using System;
using System.Numerics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Coursework;

public class Camera
{
    public Vector2 Position;
    public float zoom = 1.5f;
    private readonly GraphicsDevice _graphicsDevice;
    public Camera(GraphicsDevice graphicsDevice) => _graphicsDevice = graphicsDevice;
    
    private Vector2 ScreenCentre => new Vector2(_graphicsDevice.Viewport.Width / 2, _graphicsDevice.Viewport.Height / 2);
    
    public Matrix Transform => Matrix.CreateTranslation(-Position.X, -Position.Y, 0) *
                               Matrix.CreateScale(zoom, zoom, 1) *
                               Matrix.CreateTranslation(ScreenCentre.X, ScreenCentre.Y, 0);

    public void Follow(Vector2 target, float dt, Rectangle worldBounds)
    {
        Position = Vector2.Lerp(Position, target, 1f - MathF.Exp(-80f * dt));
        float halfW = ScreenCentre.X / zoom;
        float halfH = ScreenCentre.Y / zoom;
        Position.X = MathHelper.Clamp(Position.X, worldBounds.Left + halfW, worldBounds.Right - halfW);
        Position.Y = MathHelper.Clamp(Position.Y, worldBounds.Top + halfH, worldBounds.Bottom - halfH);
    }
    
    public Vector2 ScreenToWorld(Vector2 Screen) => Vector2.Transform(Screen, Matrix.Invert(Transform));
}