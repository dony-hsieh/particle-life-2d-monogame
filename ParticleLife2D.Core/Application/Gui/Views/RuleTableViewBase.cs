using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.Core.Application.Gui.Views;

public abstract class RuleTableViewBase : IGuiView
{
    protected static readonly float TableGridGapSize = 5.0f;
    protected static readonly float HoveredHighlightBorderThickness = 2.0f;
    protected static readonly float SelectedHighlightBorderThickness = 3.0f;

    protected readonly RuleTablePresenterBase _presenter;

    protected int _selectedRow;
    protected int _selectedColumn;
    protected float _selectedRuleValue;
    protected uint[] _particleTypeColors;
    protected float _upperBound;
    protected float _lowerBound;

    public string SliderLabel { get; set; } = "";

    protected RuleTableViewBase(RuleTablePresenterBase presenter)
    {
        _presenter = presenter;

        _selectedRow = -1;
        _selectedColumn = -1;
        _selectedRuleValue = 0.0f;
        _particleTypeColors = new uint[presenter.ParticleTypeNumber];
    }

    public virtual bool Render()
    {
        CheckSelectedIndices();
        GetCurrentStates();

        ImDrawListPtr drawList = ImGui.GetWindowDrawList();
        NumVector2 layoutCursor = ImGui.GetCursorScreenPos();
        NumVector2 tableSize = new(ImGui.CalcItemWidth());
        int fieldCount = _presenter.FieldCount;
        float rectSize = (tableSize.X - fieldCount * TableGridGapSize) / (fieldCount + 1);
        float fieldCircleRadius = rectSize * 0.5f * 0.9f;

        int row, col;
        float rectX, rectY;
        NumVector2 topLeft, bottomRight;

        // Row particle type colors
        for (row = 0; row < fieldCount; row++)
        {
            rectX = layoutCursor.X;
            rectY = layoutCursor.Y + (row + 1) * (rectSize + TableGridGapSize);

            // Draw field color circles
            drawList.AddCircleFilled(
                new NumVector2(rectX + rectSize * 0.5f, rectY + rectSize * 0.5f),
                fieldCircleRadius,
                _particleTypeColors[row]);

            // Display the tip of particle type id
            topLeft = new NumVector2(rectX, rectY);
            bottomRight = new NumVector2(rectX + rectSize, rectY + rectSize);
            if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
            {
                ImGui.SetTooltip($"Type_{row + 1}");
            }
        }

        // Column particle type colors
        for (col = 0; col < fieldCount; col++)
        {
            rectX = layoutCursor.X + (col + 1) * (rectSize + TableGridGapSize);
            rectY = layoutCursor.Y;

            // Draw field color circles
            drawList.AddCircleFilled(
                new NumVector2(rectX + rectSize * 0.5f, rectY + rectSize * 0.5f),
                fieldCircleRadius,
                _particleTypeColors[col]);

            // Display the tip of particle type id
            topLeft = new NumVector2(rectX, rectY);
            bottomRight = new NumVector2(rectX + rectSize, rectY + rectSize);
            if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
            {
                ImGui.SetTooltip($"Type_{col + 1}");
            }
        }

        // Value rects of RuleTable
        bool isValueRectHovered = false;
        int hoveredRow = -1;
        int hoveredCol = -1;
        for (row = 0; row < fieldCount; row++)
        {
            for (col = 0; col < fieldCount; col++)
            {
                rectX = layoutCursor.X + (col + 1) * (rectSize + TableGridGapSize);
                rectY = layoutCursor.Y + (row + 1) * (rectSize + TableGridGapSize);
                topLeft = new NumVector2(rectX, rectY);
                bottomRight = new NumVector2(rectX + rectSize, rectY + rectSize);

                drawList.AddRectFilled(
                    topLeft,
                    bottomRight,
                    _presenter.GetNormalizedColorScale(row, col));

                // Check hovering of value rect
                if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
                {
                    // Draw highlight row field circle
                    drawList.AddCircle(
                        new NumVector2(
                            layoutCursor.X + rectSize * 0.5f,
                            layoutCursor.Y + (row + 1) * (rectSize + TableGridGapSize) + rectSize * 0.5f),
                        fieldCircleRadius,
                        0xFFFFFFFF,
                        HoveredHighlightBorderThickness);

                    // Draw highlight column field circle
                    drawList.AddCircle(
                        new NumVector2(
                            layoutCursor.X + (col + 1) * (rectSize + TableGridGapSize) + rectSize * 0.5f,
                            layoutCursor.Y + rectSize * 0.5f),
                        fieldCircleRadius,
                        0xFFFFFFFF,
                        HoveredHighlightBorderThickness);

                    // Draw highlight rect
                    drawList.AddRect(topLeft, bottomRight, 0xFFFFFFFF, 0.0f, HoveredHighlightBorderThickness);
                    // The tip of value
                    ImGui.SetTooltip($"{row + 1} -> {col + 1}\n{_presenter.GetRuleValue(row, col):F3}");

                    isValueRectHovered = true;
                    hoveredRow = row;
                    hoveredCol = col;
                }
            }
        }

        // Highlight selected value rect
        if (_selectedRow != -1 && _selectedColumn != -1)
        {
            rectX = layoutCursor.X + (_selectedColumn + 1) * (rectSize + TableGridGapSize);
            rectY = layoutCursor.Y + (_selectedRow + 1) * (rectSize + TableGridGapSize);
            topLeft = new NumVector2(rectX, rectY);
            bottomRight = new NumVector2(rectX + rectSize, rectY + rectSize);
            drawList.AddRect(topLeft, bottomRight, 0xFFFFFFFF, 0.0f, SelectedHighlightBorderThickness);
        }

        // Clicking logic of value rect
        if (isValueRectHovered && ImGui.IsMouseClicked(ImGuiMouseButton.Left) && hoveredRow != -1 && hoveredCol != -1)
        {
            _selectedRow = hoveredRow;
            _selectedColumn = hoveredCol;
            _selectedRuleValue = _presenter.GetRuleValue(_selectedRow, _selectedColumn);
        }

        // Move layout cursor by the size of component manually
        ImGui.Dummy(tableSize);
        ImGui.Spacing();

        // Rule value slider
        ImGui.Text(SliderLabel);
        ImGui.BeginDisabled(_selectedRow == -1 || _selectedColumn == -1);
        bool isSliderChanged = ImGui.SliderFloat(
            $"({_selectedRow + 1} -> {_selectedColumn + 1})##RuleValueSlider",
            ref _selectedRuleValue,
            _presenter.LowerBound,
            _presenter.UpperBound,
            "%.3f",
            ImGuiSliderFlags.AlwaysClamp);
        if (isSliderChanged)
        {
            _presenter.ChangeRuleValue(_selectedRow, _selectedColumn, _selectedRuleValue);
        }
        ImGui.EndDisabled();
        ImGui.Spacing();

        // Randomizing button
        if (ImGui.Button("Randomize Rule Values"))
        {
            _presenter.RandomizeRuleTable();
        }

        // Settings of value bounds of rule table
        if (_presenter.CanValueBoundsBeModified)
        {
            ImGui.Spacing();
            ImGui.SeparatorText("Rule Value Bounds");
            bool bdChanged = ImGui.SliderFloat(
                "Lower Bound",
                ref _lowerBound,
                vMin: _presenter.MinLowerBound,
                vMax: _upperBound,
                format: "%.3f",
                flags: ImGuiSliderFlags.AlwaysClamp);
            bdChanged = ImGui.SliderFloat(
                "Upper Bound",
                ref _upperBound,
                vMin: _lowerBound,
                vMax: _presenter.MaxUpperBound,
                format: "%.3f",
                flags: ImGuiSliderFlags.AlwaysClamp) || bdChanged;
            if (bdChanged)
            {
                _presenter.ChangeRuleValueBounds(_lowerBound, _upperBound);
            }
        }

        return false;
    }

    protected virtual void GetCurrentStates()
    {
        _presenter.GetParticleTypeColors(ref _particleTypeColors);

        if (_selectedRow != -1 && _selectedColumn != -1)
        {
            _selectedRuleValue = _presenter.GetRuleValue(_selectedRow, _selectedColumn);
        }

        _upperBound = _presenter.UpperBound;
        _lowerBound = _presenter.LowerBound;
    }

    protected void CheckSelectedIndices()
    {
        int fieldCount = _presenter.FieldCount;
        
        if (_selectedRow >= fieldCount || _selectedColumn >= fieldCount)
        {
            _selectedRow = -1;
            _selectedColumn = -1;
            _selectedRuleValue = 0.0f;
        }
    }
}
