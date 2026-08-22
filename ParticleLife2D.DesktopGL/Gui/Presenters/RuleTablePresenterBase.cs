using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.Simulation;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public abstract class RuleTablePresenterBase
{
    protected readonly IReadOnlyRuleTableFloat _ruleTable;
    protected readonly IReadOnlyParticleTypeCollection _particleTypes;
    protected readonly ICommandDispatcher _commandDispatcher;
    protected readonly ColorScaleMapping _colorScaleMapping;

    public int ParticleTypeNumber => _particleTypes.Count;
    public int FieldCount => _ruleTable.FieldCount;
    public float UpperBound => _ruleTable.UpperBound;
    public float LowerBound => _ruleTable.LowerBound;
    public bool CanValueBoundsBeModified { get; set; } = false;

    protected RuleTablePresenterBase(IReadOnlyRuleTableFloat ruleTable,
                                     IReadOnlyParticleTypeCollection particleTypes,
                                     ICommandDispatcher commandDispatcher,
                                     ColorScaleMapping colorScaleMapping)
    {
        _ruleTable = ruleTable;
        _particleTypes = particleTypes;
        _commandDispatcher = commandDispatcher;
        _colorScaleMapping = colorScaleMapping;
    }

    public virtual void GetParticleTypeColors(ref uint[] container)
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

    public virtual uint GetNormalizedColorScale(int rowIndex, int colIndex)
    {
        return _colorScaleMapping.GetColorAbgr(_ruleTable.GetNormalizedValue(rowIndex, colIndex));
    }

    public virtual float GetRuleValue(int rowIndex, int colIndex)
    {
        return _ruleTable[rowIndex, colIndex];
    }

    public virtual void ChangeRuleValue(int rowIndex, int colIndex, float ruleValue)
    {
        _commandDispatcher.Dispatch(new ChangeRuleValueCommand(
            RuleTable: _ruleTable,
            RowIndex: rowIndex,
            ColIndex: colIndex,
            RuleValue: ruleValue));
    }

    public virtual void RandomizeRuleTable()
    {
        _commandDispatcher.Dispatch(new RandomizeRuleTableCommand(_ruleTable));
    }

    public virtual void ChangeRuleValueBounds(float lowerBound, float upperBound)
    {
        _commandDispatcher.Dispatch(new ChangeRuleValueBoundsCommand(
            RuleTable: _ruleTable,
            LowerBound: lowerBound,
            UpperBound: upperBound));
    }
}
