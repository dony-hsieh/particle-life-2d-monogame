using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.DesktopGL.Application.Gui.Presenters;

public class ParticleTypePopupPickerPresenter
{
    private readonly IReadOnlyParticleTypeCollection _particleTypes;

    public int ParticleTypeNumber => _particleTypes.Count;

    public ParticleTypePopupPickerPresenter(ISpaceState space)
    {
        _particleTypes = space.ParticleTypes;
    }

    public uint GetParticleTypeColorUint(int particleTypeId)
    {
        return _particleTypes[particleTypeId].ToAbgrUint();
    }

    public NumVector4 GetParticleTypeColorVector4(int particleTypeId)
    {
        return _particleTypes[particleTypeId].ToNormalizedRgbaVector();
    }
}
