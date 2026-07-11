using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class FpsHud
{
    public double _updateInterval = 1.0f;  // Determine the time interval of hud update.
    private double _drawnFrames = 0.0;  // Accumulate the number of drawn frames in the update interval.
    private double _updateCalls = 0.0;  // Accumulate the number of calls of Update() method in the update interval.
    private double _totalElapsed = 0.0;
    public string _text = "";

    /// <summary>
    /// Determine the time interval of hud update.
    /// The unit is seconds.
    /// </summary>
    public double UpdateInterval
    {
        get => _updateInterval;
        set => _updateInterval = value;
    }

    /// <summary>
    /// The msgFrequency here is the reporting time to update the message.
    /// </summary>
    public void Update(GameTime gameTime)
    {
        _totalElapsed += gameTime.ElapsedGameTime.TotalSeconds;

        if (_totalElapsed >= _updateInterval)
        {
            // Update text
            _text = $" Fps: {(_drawnFrames / _totalElapsed):F6}"
                + $"\n Elapsed time: {_totalElapsed:F6}"
                + $"\n Updates: {_updateCalls}"
                + $"\n Frames: {_drawnFrames}";

            // Reset accumulations
            _totalElapsed = 0;
            _drawnFrames = 0;
            _updateCalls = 0;
        }

        _updateCalls++;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font, Vector2 displayPosition, Color fontColor)
    {
        spriteBatch.DrawString(font, _text, displayPosition, fontColor);
        _drawnFrames++;
    }
}
