using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.DesktopGL.MonoGameCore.Input;
using System;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class Camera2D
{
    private readonly GraphicsDevice _graphicsDevice;

    private float _zoom;
    private float _targetZoom;
    private float _zoomSensitivity;
    private float _maxZoom;
    private float _minZoom;
    
    public float MaxZoom
    {
        get => _maxZoom;
        set => _maxZoom = Math.Max(value, _minZoom);
    }
    public float MinZoom
    {
        get => _minZoom;
        set => _minZoom = Math.Min(value, _maxZoom);
    }
    public float ZoomSensitivity
    {
        get => _zoomSensitivity;
        set => _zoomSensitivity = Math.Clamp(value, 0.0f, 1.0f);
    }
    public float TargetZoom
    {
        get => _targetZoom;
        set => _targetZoom = Math.Clamp(value, _minZoom, _maxZoom);
    }

    public Vector2 Position { get; set; } = Vector2.Zero;

    public Camera2D(GraphicsDevice graphicsDevice, float minZoom, float maxZoom, float zoomSensitivity)
    {
        if (minZoom > maxZoom)
        {
            throw new ArgumentException("The minZoom cannot be greater than the maxZoom.");
        }

        _graphicsDevice = graphicsDevice;
        _minZoom = minZoom;
        _maxZoom = maxZoom;
        _zoom = 1.0f;

        ZoomSensitivity = zoomSensitivity;
        TargetZoom = 1.0f;
    }

    public void UpdateMouseOperations(MouseInfo mouse)
    {
        // Zoom
        if (mouse.ScrollWheelDelta > 0)
        {
            ZoomIn();
        }
        else if (mouse.ScrollWheelDelta < 0)
        {
            ZoomOut();
        }

        // Drag
        if (mouse.IsButtonPressing(MouseButton.Left))
        {
            // Move by opposite direction of mouse delta
            MoveBy(-mouse.XDelta, -mouse.YDelta);
        }
    }

    public void Update(GameTime gameTime, MouseInfo mouse)
    {
        // Compute the lerp of zoom
        float zoomDelta = (_targetZoom - _zoom) * (1.0f - (float)Math.Exp(-10.0f * gameTime.ElapsedGameTime.TotalSeconds));
        float oldZoom = _zoom;
        _zoom += zoomDelta;

        // 將縮放中心點向鼠標位置平移，視覺上變成畫面以鼠標位置為中心縮放
        if (Math.Abs(zoomDelta) > float.Epsilon)
        {
            float screenCenterX = _graphicsDevice.Viewport.Width * 0.5f;
            float screenCenterY = _graphicsDevice.Viewport.Height * 0.5f;
            float translation = (1.0f / oldZoom) - (1.0f / _zoom);

            Position += new Vector2(
                (mouse.X - screenCenterX) * translation,
                (mouse.Y - screenCenterY) * translation);
        }
    }

    public void SetHardZoom(float zoom)
    {
        TargetZoom = zoom;
        _zoom = zoom;
    }

    public Matrix GetTransformMatrix()
    {
        float screenCenterX = _graphicsDevice.Viewport.Width * 0.5f;
        float screenCenterY = _graphicsDevice.Viewport.Height * 0.5f;

        // 1. 將世界坐標系以向量 <Camera2D.Position.X, Camera2D.Position.Y> 平移，
        //    相當於將 Camera2D 的世界座標系位置對齊螢幕坐標系的原點。
        // 2. 套用縮放矩陣。
        // 3. 將螢幕坐標系往螢幕中心平移，相當於將螢幕坐標系的原點對齊螢幕中心，
        //    視覺上看起來會是整個世界坐標系以視窗為中心縮放。
        // ---------------------------------------------------------------------
        // 這個變換矩陣的核心是把世界座標系轉換成螢幕座標系，可以以下公式概括:
        //     ScreenPos = (WorldPos - CameraPos) * ZoomFactor + ScreenCenterPos
        // ---------------------------------------------------------------------
        return Matrix.CreateTranslation(new Vector3(-Position.X, -Position.Y, 0))
            * Matrix.CreateScale(new Vector3(_zoom, _zoom, 1))
            * Matrix.CreateTranslation(new Vector3(screenCenterX, screenCenterY, 0));
    }

    public void MoveBy(float dx, float dy)
    {
        Position = new Vector2(Position.X + dx / _zoom, Position.Y + dy / _zoom);
    }

    public void ZoomIn(int amount = 1)
    {
        TargetZoom *= (float)Math.Pow(1.0f + _zoomSensitivity, Math.Max(amount, 1));
    }

    public void ZoomOut(int amount = 1)
    {
        TargetZoom /= (float)Math.Pow(1.0f + _zoomSensitivity, Math.Max(amount, 1));
    }
}
