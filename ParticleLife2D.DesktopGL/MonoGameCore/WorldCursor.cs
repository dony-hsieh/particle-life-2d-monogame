using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.DesktopGL.MonoGameCore.Input;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class WorldCursor
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly Camera2D _camera;

    private Vector2 _position;

    public Vector2 Position => _position;

    public WorldCursor(GraphicsDevice graphicsDevice, Camera2D camera)
    {
        _graphicsDevice = graphicsDevice;
        _camera = camera;
        _position = Vector2.Zero;
    }

    public void Update(MouseInfo mouse)
    {
        float screenCenterX = _graphicsDevice.Viewport.Width * 0.5f;
        float screenCenterY = _graphicsDevice.Viewport.Height * 0.5f;

        // 從螢幕坐標系(滑鼠的位置)轉換成世界坐標系
        float cursorX = (mouse.X - screenCenterX) / _camera.CurrentZoom + _camera.CurrentPosition.X;
        float cursorY = (mouse.Y - screenCenterY) / _camera.CurrentZoom + _camera.CurrentPosition.Y;

        _position = new Vector2(cursorX, cursorY);
    }
}
