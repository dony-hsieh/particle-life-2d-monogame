using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class FpsHud
{ 
    private double _drawCounter = 0.0;  // Accumulate the number of drawn frames in the update interval.
    private double _updateCounter = 0.0;  // Accumulate the number of calls of Update() method in the update interval.
    private double _totalElapsed = 0.0;
    private string _text = "";

    public SpriteFont? Font { get; set; }
    public Vector2 Position { get; set; }
    public Color Color { get; set; }

    /// <summary>
    /// // Determine the time interval of hud update.
    /// </summary>
    public double UpdateInterval { get; set; }

    public FpsHud(SpriteFont font, Vector2 position, Color color, double updateInterval = 1.0)
    {
        Font = font;
        Position = position;
        Color = color;
        UpdateInterval = updateInterval;
    }

    public void Update(GameTime gameTime)
    {
        _totalElapsed += gameTime.ElapsedGameTime.TotalSeconds;

        if (_totalElapsed >= UpdateInterval)
        {
            // Update text
            _text = $"Fps : {(_drawCounter / _totalElapsed):F6}"
                + $"    Elapsed time : {_totalElapsed:F6}"
                + $"    Updates / Draws : {_updateCounter} / {_drawCounter}";

            // Reset accumulations
            _totalElapsed -= UpdateInterval;
            _drawCounter = 0;
            _updateCounter = 0;
        }

        _updateCounter++;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.DrawString(Font, _text, Position, Color);
        _drawCounter++;
    }

    public void Dispose()
    {
        Font = null;
    }
}
