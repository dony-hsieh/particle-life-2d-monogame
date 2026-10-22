namespace ParticleLife2D.Core.Application.Gui;

public interface IGuiView
{
    /// <summary>
    /// Render GUI content.
    /// </summary>
    /// <remarks>
    /// The caller can determine whether a status change has occurred by checking the returned value.
    /// </remarks>
    /// <returns>
    /// True if any status change occurred during this rendering. Otherwise false.
    /// </returns>
    public bool Render();
}
