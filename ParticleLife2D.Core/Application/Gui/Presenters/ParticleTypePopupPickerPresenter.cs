using ParticleLife2D.Core.Extensions;
using ParticleLife2D.Core.Simulation;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class ParticleTypePopupPickerPresenter
{
    private readonly ISpaceState _space;

    public int ParticleTypeNumber => _space.ParticleTypes.Count;

    public ParticleTypePopupPickerPresenter(ISpaceState space)
    {
        _space = space;
    }

    public uint GetParticleTypeColorUint(int particleTypeId)
    {
        return _space.ParticleTypes[particleTypeId].ToAbgrUint();
    }

    public NumVector4 GetParticleTypeColorVector4(int particleTypeId)
    {
        return _space.ParticleTypes[particleTypeId].ToNormalizedRgbaVector();
    }
}
