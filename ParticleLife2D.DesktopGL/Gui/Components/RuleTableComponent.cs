using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using System;
using System.Numerics;

namespace ParticleLife2D.DesktopGL.Gui.Components;

public class RuleTableComponent : IGuiComponent
{
    private static readonly float TableGridGapSize = 5.0f;
    private static readonly float SelectedRectBorderThickness = 3.0f;

    private readonly RuleTablePresenter _presenter;
    private readonly Vector2 _tableSize;
    private readonly string _label;

    private int _selectedRow;
    private int _selectedColumn;
    private float _selectedRuleValue;
    private uint[] _particleTypeColors;

    public RuleTableComponent(RuleTablePresenter presenter,
                              Vector2 tableSize,
                              string label)
    {
        _presenter = presenter;
        _tableSize = tableSize;
        _label = label;

        _selectedRow = -1;
        _selectedColumn = -1;
        _selectedRuleValue = 0.0f;

        _particleTypeColors = new uint[presenter.ParticleTypeNumber];
    }

    public void Render()
    {
        _presenter.GetParticleTypeColors(ref _particleTypeColors);

        ImDrawListPtr drawList = ImGui.GetWindowDrawList();
        Vector2 layoutCursor = ImGui.GetCursorScreenPos();
        int fieldCount = _presenter.FieldCount;
        float rectSize = (Math.Min(_tableSize.X, _tableSize.Y) - fieldCount * TableGridGapSize) / (fieldCount + 1);
        float fieldCircleRadius = rectSize * 0.5f * 0.9f;

        int row, col;
        float rectX, rectY;
        Vector2 topLeft, bottomRight;

        // Row particle type colors
        for (row = 0; row < fieldCount; row++)
        {
            rectX = layoutCursor.X;
            rectY = layoutCursor.Y + (row + 1) * (rectSize + TableGridGapSize);

            // Draw field color circles
            drawList.AddCircleFilled(
                new Vector2(rectX + rectSize / 2, rectY + rectSize / 2),
                fieldCircleRadius,
                _particleTypeColors[row]);

            // Display the tip of particle type id
            topLeft = new Vector2(rectX, rectY);
            bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);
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
                new Vector2(rectX + rectSize / 2, rectY + rectSize / 2),
                fieldCircleRadius,
                _particleTypeColors[col]);

            // Display the tip of particle type id
            topLeft = new Vector2(rectX, rectY);
            bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);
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
                topLeft = new Vector2(rectX, rectY);
                bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);

                drawList.AddRectFilled(
                    topLeft,
                    bottomRight,
                    _presenter.GetNormalizedColorScale(row, col));

                // Check hovering of value rect
                if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
                {
                    // Add highlight rect and the tip of value
                    drawList.AddRect(topLeft, bottomRight, 0xFFFFFFFF);
                    ImGui.SetTooltip($"{_presenter.GetRuleValue(row, col):F3}");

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
            topLeft = new Vector2(rectX, rectY);
            bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);
            drawList.AddRect(topLeft, bottomRight, 0xFFFFFFFF, 0.0f, SelectedRectBorderThickness);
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

        // Rule value slider
        ImGui.Text(_label);
        ImGui.BeginDisabled(_selectedRow == -1 || _selectedColumn == -1);
        bool isSliderChanged = ImGui.SliderFloat(
            $"({_selectedRow + 1} -> {_selectedColumn + 1})##RuleValueSlider",
            ref _selectedRuleValue,
            _presenter.RuleValueLowerBound,
            _presenter.RuleValueUpperBound,
            "%.3f");
        if (isSliderChanged)
        {
            _presenter.ChangeRuleValue(_selectedRow, _selectedColumn, _selectedRuleValue);
        }
        ImGui.EndDisabled();
    }
}
