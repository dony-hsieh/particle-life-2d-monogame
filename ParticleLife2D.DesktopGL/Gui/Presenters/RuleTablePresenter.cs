using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Command;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class RuleTablePresenter
{
    private readonly IReadOnlyParticleTypeCollection _particleTypes;
    private readonly IReadOnlyRuleTableFloat _ruleTable;
    private readonly ICommandDispatcher _commandDispatcher;
    private ColorScaleMapping _colorScaleMapping;

    public int ParticleTypeNumber => _particleTypes.Count;
    public int FieldCount => _ruleTable.FieldCount;
    public float RuleValueUpperBound => _ruleTable.UpperBound;
    public float RuleValueLowerBound => _ruleTable.LowerBound;

    public RuleTablePresenter(IReadOnlyParticleTypeCollection particleTypeCollection,
                              IReadOnlyRuleTableFloat ruleTable,
                              ICommandDispatcher commandDispatcher,
                              ColorScaleMapping colorScaleMapping)
    {
        _particleTypes = particleTypeCollection;
        _ruleTable = ruleTable;
        _commandDispatcher = commandDispatcher;
        _colorScaleMapping = colorScaleMapping;
    }

    public void GetParticleTypeColors(ref uint[] container)
    {
        if (container.Length != _particleTypes.Count)
        {
            container = new uint[_particleTypes.Count];
        }

        for (int i = 0; i < container.Length; i++)
        {
            container[i] = _particleTypes[i].ToAbgrUint();
        }
    }

    public uint GetNormalizedColorScale(int rowIndex, int colIndex)
    {
        return _colorScaleMapping.GetColorAbgr(_ruleTable.GetNormalizedValue(rowIndex, colIndex));
    }

    public float GetRuleValue(int rowIndex, int colIndex)
    {
        return _ruleTable[rowIndex, colIndex];
    }

    public void ChangeRuleValue(int rowIndex, int colIndex, float ruleValue)
    {
        _commandDispatcher.Dispatch(new ChangeRuleValueCommand(
            RuleTable: _ruleTable,
            RowIndex: rowIndex,
            ColIndex: colIndex,
            RuleValue: ruleValue));
    }
}
