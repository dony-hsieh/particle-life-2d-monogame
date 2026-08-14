using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Text;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class FpsOverlay
{
    private readonly FpsCounter _fpsCounter;
    private readonly StringBuilder _renderingText;

    private int _updateCount;

    public FpsCounter FpsCounter => _fpsCounter;
    public SpriteFont Font { get; set; }
    public Color Color { get; set; }
    public Vector2 Position { get; set; }

    public FpsOverlay(FpsCounter fpsCounter, SpriteFont font, Vector2 position, Color color)
    {
        _fpsCounter = fpsCounter;
        _renderingText = new StringBuilder($"FPS : 999");
        Font = font;
        Position = position;
        Color = color;
    }

    public void Update(GameTime gameTime)
    {
        _fpsCounter.Update(gameTime);

        int newUpdateCount = _fpsCounter.UpdateCount;
        if (_updateCount != newUpdateCount)
        {
            _updateCount = newUpdateCount;
            _renderingText.Clear();
            _renderingText.Append($"FPS : {Math.Min(_fpsCounter.Fps, 999):F0}");
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.DrawString(Font, _renderingText, Position, Color);
    }

    public Vector2 GetMeasuringSize()
    {
        if (Font != null)
        {
            return Font.MeasureString(_renderingText);
        }

        return Vector2.Zero;
    }
}
