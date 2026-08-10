using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class Camera2D
{
    private readonly GraphicsDevice _graphicsDevice;
    private float _zoom = 1.0f;

    public float Zoom
    {
        get => _zoom;
        set { _zoom = Math.Clamp(value, MinZoom, MaxZoom); }
    }

    public Vector2 Position { get; set; }
    public float MinZoom { get; set; } = 0.1f;
    public float MaxZoom { get; set; } = 10.0f;
    public float ZoomStep { get; set; } = 0.1f;

    public Camera2D(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
        Position = new Vector2(_graphicsDevice.Viewport.Width / 2, _graphicsDevice.Viewport.Height / 2);
    }

    public Matrix GetTransformMatrix()
    {
        float screenCenterX = _graphicsDevice.Viewport.Width / 2.0f;
        float screenCenterY = _graphicsDevice.Viewport.Height / 2.0f;

        Matrix transform = Matrix.CreateTranslation(new Vector3(-Position.X, -Position.Y, 0))
            * Matrix.CreateScale(new Vector3(Zoom, Zoom, 1))
            * Matrix.CreateTranslation(new Vector3(screenCenterX, screenCenterY, 0));

        return transform;
    }

    public void MoveBy(float dx, float dy)
    {
        Position = new Vector2(Position.X + dx / _zoom, Position.Y + dy / _zoom);
    }

    public void ZoomIn(float stepFactor = 1.0f)
    {
        Zoom += stepFactor * ZoomStep;
    }

    public void ZoomOut(float stepFactor = 1.0f)
    {
        Zoom -= stepFactor * ZoomStep;
    }
}
