using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using System;
using System.Numerics;

namespace ParticleLife2D.DesktopGL.Gui.Components;

public class RuleTableComponent : IGuiComponent
{
    private const float TABLE_GRID_GAP = 5.0f;
    private const float SELECTED_RECT_BORDER_THICKNESS = 3.0f;

    private readonly RuleTablePresenter _presenter;

    private Vector2 _tableSize;
    private ColorScaleMapping _colorScaleMapping;
    private string _componentLabel;
    private int _selectedRow;
    private int _selectedColumn;
    private float _selectedRuleValue;

    public RuleTableComponent(RuleTablePresenter presenter,
                              ColorScaleMapping colorScaleMapping,
                              float tableSize,
                              string label)
    {
        _componentLabel = label;
        _presenter = presenter;
        _tableSize = new Vector2(tableSize, tableSize);
        _colorScaleMapping = colorScaleMapping;

        _selectedRow = -1;
        _selectedColumn = -1;
        _selectedRuleValue = 0.0f;
    }

    public void Render()
    {
        ImDrawListPtr drawList = ImGui.GetWindowDrawList();
        Vector2 layoutCursor = ImGui.GetCursorScreenPos();
        int fieldCount = _presenter.FieldCount;
        float rectSize = (Math.Min(_tableSize.X, _tableSize.Y) - fieldCount * TABLE_GRID_GAP) / (fieldCount + 1);
        float colorCircleRadius = rectSize / 2;
        bool isValueRectHovered = false;
        int hoveredRow = -1;
        int hoveredCol = -1;

        int row, col;
        float rectX, rectY, ruleValue;
        Vector2 topLeft, bottomRight;

        // Row particle type colors
        for (row = 0; row < fieldCount; row++)
        {
            rectX = layoutCursor.X;
            rectY = layoutCursor.Y + (row + 1) * (rectSize + TABLE_GRID_GAP);

            drawList.AddCircleFilled(
                new Vector2(rectX + rectSize / 2, rectY + rectSize / 2),
                colorCircleRadius,
                _presenter.GetParticleTypeColor(row).ToAbgrUint());

            // Display the tip of particle type id
            topLeft = new Vector2(rectX, rectY);
            bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);
            if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
            {
                ImGui.SetTooltip($"Type_{row}");
            }
        }

        // Column particle type colors
        for (col = 0; col < fieldCount; col++)
        {
            rectX = layoutCursor.X + (col + 1) * (rectSize + TABLE_GRID_GAP);
            rectY = layoutCursor.Y;

            drawList.AddCircleFilled(
                new Vector2(rectX + rectSize / 2, rectY + rectSize / 2),
                colorCircleRadius,
                _presenter.GetParticleTypeColor(col).ToAbgrUint());

            // Display the tip of particle type id
            topLeft = new Vector2(rectX, rectY);
            bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);
            if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
            {
                ImGui.SetTooltip($"Type_{col}");
            }
        }

        // Value rects of RuleTable
        for (row = 0; row < fieldCount; row++)
        {
            for (col = 0; col < fieldCount; col++)
            {
                rectX = layoutCursor.X + (col + 1) * (rectSize + TABLE_GRID_GAP);
                rectY = layoutCursor.Y + (row + 1) * (rectSize + TABLE_GRID_GAP);
                ruleValue = _presenter.GetRuleValue(row, col);
                topLeft = new Vector2(rectX, rectY);
                bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);

                drawList.AddRectFilled(
                    topLeft,
                    bottomRight,
                    _colorScaleMapping.GetColorAbgr(_presenter.GetNormalizedRuleValue(row, col)));

                // Check hovering of value rect
                if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
                {
                    // Add highlight rect and the tip of value
                    drawList.AddRect(topLeft, bottomRight, 0xFFFFFFFF);
                    ImGui.SetTooltip($"{ruleValue:F3}");

                    isValueRectHovered = true;
                    hoveredRow = row;
                    hoveredCol = col;
                }
            }
        }

        // Highlight selected value rect
        if (_selectedRow != -1 && _selectedColumn != -1)
        {
            rectX = layoutCursor.X + (_selectedColumn + 1) * (rectSize + TABLE_GRID_GAP);
            rectY = layoutCursor.Y + (_selectedRow + 1) * (rectSize + TABLE_GRID_GAP);
            topLeft = new Vector2(rectX, rectY);
            bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);
            drawList.AddRect(topLeft, bottomRight, 0xFFFFFFFF, 0.0f, SELECTED_RECT_BORDER_THICKNESS);
        }

        // Clicking logic of value rect
        if (isValueRectHovered && ImGui.IsMouseClicked(ImGuiMouseButton.Left) && hoveredRow != -1 && hoveredCol != -1)
        {
            _selectedRow = hoveredRow;
            _selectedColumn = hoveredCol;
            _selectedRuleValue = _presenter.GetRuleValue(_selectedRow, _selectedColumn);
        }

        // Move layout cursor by the size of component manually
        ImGui.Dummy(_tableSize);

        // Value slider and its value changing event
        ImGui.Text(_componentLabel + $" ({_selectedRow} -> {_selectedColumn})");
        ImGui.SetNextItemWidth(_tableSize.X);
        ImGui.BeginDisabled(_selectedRow == -1 || _selectedColumn == -1);
        bool isSliderChanged = ImGui.SliderFloat(
            "##RuleValueSlider",
            ref _selectedRuleValue,
            _presenter.RuleValueLowerBound,
            _presenter.RuleValueUpperBound,
            "%.3f");
        if (isSliderChanged)
        {
            _presenter.SetRuleValue(_selectedRow, _selectedColumn, _selectedRuleValue);
        }
        ImGui.EndDisabled();
    }
}
