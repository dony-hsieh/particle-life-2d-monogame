using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class RuleTablePresenter
{
    private readonly IReadOnlyParticleTypeCollection _particleTypes;
    private readonly IReadOnlyRuleTableFloat _ruleTable;
    private ColorScaleMapping _colorScaleMapping;

    public int FieldCount => _ruleTable.FieldCount;
    public float RuleValueUpperBound => _ruleTable.UpperBound;
    public float RuleValueLowerBound => _ruleTable.LowerBound;

    public RuleTablePresenter(IReadOnlyParticleTypeCollection particleTypeCollection,
                              IReadOnlyRuleTableFloat ruleTable,
                              ColorScaleMapping colorScaleMapping)
    {
        _particleTypes = particleTypeCollection;
        _ruleTable = ruleTable;
        _colorScaleMapping = colorScaleMapping;
    }

    public uint GetParticleTypeColor(int particleTypeId)
    {
        return _particleTypes.GetColor(particleTypeId).ToAbgrUint();
    }

    public uint GetNormalizedColorScale(int row, int col)
    {
        return _colorScaleMapping.GetColorAbgr(_ruleTable.GetNormalizedValue(row, col));
    }

    public float GetRuleValue(int row, int col)
    {
        return _ruleTable[row, col];
    }

    public float GetNormalizedRuleValue(int row, int col)
    {
        return _ruleTable.GetNormalizedValue(row, col);
    }

    public void SetRuleValue(int row, int col, float value)
    {
        // TODO
    }
}
