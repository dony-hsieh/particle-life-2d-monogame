using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.Core.MonoGameCore.Input;

namespace ParticleLife2D.Core.MonoGameCore;

public class WorldCursor : IWorldCursor
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly ICamera2D _camera;

    private Vector2 _position;

    public Vector2 Position => _position;

    public WorldCursor(GraphicsDevice graphicsDevice, ICamera2D camera)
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
