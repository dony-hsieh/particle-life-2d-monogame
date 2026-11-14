using Microsoft.Xna.Framework;
using System;

namespace ParticleLife2D.Core.MonoGameCore;

public class FpsCounter : IFpsCounter
{
    private double _updateInterval;
    private double _elapsedTime;
    private double _sampleTime;
    private int _frameCount;

    public double Fps { get; private set; }
    public double LastElapsedTime { get; private set; }
    public int LastFrameCount { get; private set; }

    public FpsCounter(double updateInterval)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(updateInterval, 0);

        _updateInterval = updateInterval;
        _elapsedTime = 0;
        _sampleTime = 0;
        _frameCount = 0;

        Fps = 0;
        LastElapsedTime = 0;
        LastFrameCount = 0;
    }

    /// <summary>Update fps counter with gameTime.</summary>
    /// <returns>
    /// True when the Fps attribute is updated in current frame. Otherwise false.
    /// </returns>
    public bool Update(GameTime gameTime)
    {
        double dt = gameTime.ElapsedGameTime.TotalSeconds;

        _elapsedTime += dt;
        _sampleTime += dt;
        _frameCount++;

        if (_elapsedTime >= _updateInterval)
        {
            Fps = _frameCount / _sampleTime;
            LastElapsedTime = _sampleTime;
            LastFrameCount = _frameCount;
            _elapsedTime -= _updateInterval;
            _sampleTime = 0;
            _frameCount = 0;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Set time interval of updating the frame counter.
    /// </summary>
    /// <param name="interval">Time interval in seconds.</param>
    public void SetUpdateInterval(double interval)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(interval, 0.0);

        _updateInterval = interval;
    }
}
