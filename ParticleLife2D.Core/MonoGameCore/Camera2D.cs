using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.Core.MonoGameCore.Input;
using System;

namespace ParticleLife2D.Core.MonoGameCore;

public class Camera2D : ICamera2D
{
    private readonly GraphicsDevice _graphicsDevice;

    private float _zoom;
    private float _targetZoom;
    private float _maxZoom;
    private float _minZoom;
    private float _zoomSensitivity;
    private float _zoomSmoothness;
    private float _panningSmoothness;
    private Vector2 _position;

    public float ZoomSensitivity
    {
        get => _zoomSensitivity;
        set => _zoomSensitivity = Math.Clamp(value, 0.0f, 1.0f);
    }
    public float ZoomSmoothness
    {
        get => _zoomSmoothness;
        set => _zoomSmoothness = Math.Clamp(value, 0.0f, 1.0f);
    }
    public float PanningSmoothness
    {
        get => _panningSmoothness;
        set => _panningSmoothness = Math.Clamp(value, 0.0f, 1.0f);
    }
    public float TargetZoom
    {
        get => _targetZoom;
        set => _targetZoom = Math.Clamp(value, _minZoom, _maxZoom);
    }
    public float CurrentZoom => _zoom;
    public Vector2 TargetPosition { get; set; }
    public Vector2 CurrentPosition => _position;
    public float MinZoom => _minZoom;
    public float MaxZoom => _maxZoom;

    public Camera2D(GraphicsDevice graphicsDevice, float minZoom, float maxZoom)
    {
        if (minZoom > maxZoom)
        {
            throw new ArgumentException(
                "Minimum zoom cannot be greater than maximum zoom.", nameof(minZoom));
        }

        _graphicsDevice = graphicsDevice;

        _zoom = 1.0f;
        _minZoom = minZoom;
        _maxZoom = maxZoom;
        ZoomSensitivity = 0.2f;
        ZoomSmoothness = 0.8621f;
        PanningSmoothness = 0.8621f;
        TargetZoom = 1.0f;

        _position = Vector2.Zero;
        TargetPosition = Vector2.Zero;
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
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // Compute the lerp of zoom
        float zoomDelta = (_targetZoom - _zoom) * ComputeLerpAmount(_zoomSmoothness, dt);
        float oldZoom = _zoom;
        _zoom += zoomDelta;

        // 將縮放中心點向鼠標位置平移，視覺上變成畫面以鼠標位置為中心縮放
        if (Math.Abs(zoomDelta) > float.Epsilon)
        {
            float screenCenterX = _graphicsDevice.Viewport.Width * 0.5f;
            float screenCenterY = _graphicsDevice.Viewport.Height * 0.5f;
            float translation = (1.0f / oldZoom) - (1.0f / _zoom);
            Vector2 offset = new(
                (mouse.X - screenCenterX) * translation,
                (mouse.Y - screenCenterY) * translation);

            // 偏移量必須同時套用到 TargetPosition 和內部的 _position
            // ，否則拖曳畫面產生的位移會干擾到縮放需要的平移補正。
            TargetPosition += offset;
            _position += offset;
        }

        // Compute the lerp of drag panning
        _position += (TargetPosition - _position) * ComputeLerpAmount(_panningSmoothness, dt);
    }

    public void SetZoomBounds(float minZoom, float maxZoom)
    {
        if (minZoom > maxZoom)
        {
            throw new ArgumentException(
                "Minimum zoom cannot be greater than maximum zoom.", nameof(minZoom));
        }

        _minZoom = minZoom;
        _maxZoom = maxZoom;
    }

    public void SetHardZoom(float zoom)
    {
        TargetZoom = zoom;
        _zoom = zoom;
    }

    public void SetHardPosition(Vector2 position)
    {
        TargetPosition = position;
        _position = position;
    }

    public Matrix GetTransformMatrix()
    {
        float screenCenterX = _graphicsDevice.Viewport.Width * 0.5f;
        float screenCenterY = _graphicsDevice.Viewport.Height * 0.5f;

        /*
         * ---------------------------------------------------------------------
         * 這個變換矩陣的概念是把世界座標系轉換成螢幕座標系，可以用下公式概括:
         *  ScreenPos = (WorldPos - CameraPos) * ZoomFactor + ScreenCenterPos
         * ---------------------------------------------------------------------
         * 
         * 1. 將世界坐標系以向量 <Camera2D.Position.X, Camera2D.Position.Y> 平移，
         *    相當於將 Camera2D 的世界座標系位置對齊螢幕坐標系的原點。
         * 2. 套用縮放矩陣。
         * 3. 將螢幕坐標系往螢幕中心平移，相當於將螢幕坐標系的原點對齊螢幕中心，
         *    視覺上看起來會是整個世界坐標系以視窗的中心為原點縮放。
         */
        return Matrix.CreateTranslation(new Vector3(-_position.X, -_position.Y, 0))
            * Matrix.CreateScale(new Vector3(_zoom, _zoom, 1))
            * Matrix.CreateTranslation(new Vector3(screenCenterX, screenCenterY, 0));
    }

    public void MoveBy(float dx, float dy)
    {
        TargetPosition = new Vector2(TargetPosition.X + dx / _zoom, TargetPosition.Y + dy / _zoom);
    }

    public void ZoomIn(int amount = 1)
    {
        TargetZoom *= (float)Math.Pow(1.0f + _zoomSensitivity, Math.Max(amount, 1));
    }

    public void ZoomOut(int amount = 1)
    {
        TargetZoom /= (float)Math.Pow(1.0f + _zoomSensitivity, Math.Max(amount, 1));
    }

    /// <summary>
    /// Set ZoomSensitivity, ZoomSmoothness, and PanningSmoothness properties to default value.
    /// </summary>
    public void ResetSettings()
    {
        ZoomSensitivity = 0.2f;
        ZoomSmoothness = 0.8621f;
        PanningSmoothness = 0.8621f;
    }

    private static float ComputeLerpAmount(float smoothness, float dt)
    {
        /*
         * - 計算 exponent 的公式是一個將 [0, 1] 映射到 [-60, -2] 的線性函數。
         * - 我自己測試平滑效果比較舒服的指數是 -10，換算成 smoothness 值大約是 0.8621。
         */
        double exponent = Math.Clamp(smoothness, 0.0f, 1.0f) * (-2 - (-60)) + (-60);
        return 1.0f - (float)Math.Exp(dt * exponent);
    }
}
