using ParticleLife2D.Core.Extensions;
using ParticleLife2D.Core.Simulation;
using ParticleLife2D.Core.Simulation.Collections;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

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
