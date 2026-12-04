using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.ErrorRendering;
using ParticleLife2D.Core.Application.Gui.Presenters;
using System.IO;
using Icon = ParticleLife2D.Core.Application.Gui.MaterialSymbolsSharpFont;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class SnapshotZipSaverView : IGuiView
{
    private readonly SnapshotZipSaverPresenter _presenter;
    private readonly string _savingFilepathTemplate;
    private readonly ErrorRenderer _errorRenderer;

    private bool _isOpen;
    private bool _shouldOpen;
    private bool _isLastFrameOpen;

    private bool _savingWorkRequested;

    private SnapshotIOWorkStatus _savingWorkStatus;
    private ErrorRenderingInfo? _savingErrorInfo;
    private string _snapshotNameBuf;
    private string _snapshotDescriptionBuf;
    private bool _containsRuleParameter;
    private bool _containsSimulationSetting;
    private bool _containsParticleSnapshot;
    private string _savingFilepath;

    public string PopupWindowId { get; set; }

    public SnapshotZipSaverView(SnapshotZipSaverPresenter presenter, string popupWindowId)
    {
        _presenter = presenter;

        /*
         * Template arguments:
         * {0} => Filename.
         */
        _savingFilepathTemplate = $"Will save to \"{_presenter.SnapshotDirectoryPath}"
            + Path.DirectorySeparatorChar
            + "{0}.zip\"";
        _errorRenderer = new ErrorRenderer();

        _isOpen = false;
        _shouldOpen = false;
        _isLastFrameOpen = false;

        _savingWorkRequested = false;

        _savingWorkStatus = SnapshotIOWorkStatus.Idle;
        _savingErrorInfo = null;
        _snapshotNameBuf = "";
        _snapshotDescriptionBuf = "";
        _containsRuleParameter = true;
        _containsSimulationSetting = true;
        _containsParticleSnapshot = true;
        _savingFilepath = "";

        PopupWindowId = popupWindowId;
    }

    public void RequestOpen()
    {
        _shouldOpen = true;
    }

    public bool Render()
    {
        /*
         * Check the moment when the modal is just closed.
         * When the modal is closed, it will notify App.
         */
        bool isPopupOpen = ImGui.IsPopupOpen(PopupWindowId);
        if (_isLastFrameOpen && !isPopupOpen)
        {
            _presenter.NotifySaverModalClosed();

            // Clear local references
            _savingErrorInfo = null;
        }
        _isLastFrameOpen = isPopupOpen;

        // Check the moment when the modal is requested to open
        if (_shouldOpen && !_isOpen)
        {
            ImGui.OpenPopup(PopupWindowId);
            _isOpen = true;
            _shouldOpen = false;

            // Reset variables
            _savingWorkRequested = false;
            _savingWorkStatus = SnapshotIOWorkStatus.Idle;
            _savingErrorInfo = null;
            _snapshotNameBuf = "";
            _snapshotDescriptionBuf = "";
            _containsRuleParameter = true;
            _containsSimulationSetting = true;
            _containsParticleSnapshot = true;
        }

        if (!_isOpen)
        {
            return false;
        }

        GetCurrentStates();

        NumVector2 viewport = ImGui.GetMainViewport().WorkSize;
        NumVector2 windowSize = new(viewport.X * 0.4625f, viewport.Y * 0.5481f);
        NumVector2 windowPosition = new(0.5f * (viewport.X - windowSize.X), 0.5f * (viewport.Y - windowSize.Y));
        ImGui.SetNextWindowSize(windowSize, ImGuiCond.Appearing);
        ImGui.SetNextWindowPos(windowPosition, ImGuiCond.Appearing);
        ImGui.SetNextWindowSizeConstraints(new NumVector2(300), new NumVector2(ImGui.GETFLTMAX()));
        if (ImGui.BeginPopupModal(PopupWindowId, ref _isOpen, ImGuiWindowFlags.NoSavedSettings))
        {
            // Can close the modal by pressing escape key
            if (ImGui.IsKeyPressed(ImGuiKey.Escape))
            {
                ClosePopupWindow();
            }

            RenderPopupWindow();

            ImGui.EndPopup();
        }

        return false;
    }

    private void RenderPopupWindow()
    {
        ImGuiStylePtr style = ImGui.GetStyle();
        NumVector2 widgetSpacing = new(0, 20);

        ImGui.Spacing();

        ImGui.PushStyleVarX(ImGuiStyleVar.ItemInnerSpacing, 2 * style.ItemInnerSpacing.X);

        // Input snapshot name
        ImGui.InputText("Snapshot Name", ref _snapshotNameBuf, 128);
        NumVector2 nameInputBoxTopLeft = ImGui.GetItemRectMin();
        NumVector2 nameInputBoxBottomRight = new(
            nameInputBoxTopLeft.X + ImGui.CalcItemWidth(),
            ImGui.GetItemRectMax().Y);

        bool isSnapshotNameValid = !string.IsNullOrWhiteSpace(_snapshotNameBuf)
            && _presenter.ValidateSnapshotName(_snapshotNameBuf);

        // Display warning rect and message if the snapshot name is invalid
        if (_snapshotNameBuf.Length > 0 && !isSnapshotNameValid)
        {
            ImDrawListPtr drawList = ImGui.GetWindowDrawList();
            drawList.AddRect(
                nameInputBoxTopLeft,
                nameInputBoxBottomRight,
                0xFF0000FF,
                style.FrameRounding);

            ImGui.PushStyleColor(ImGuiCol.Text, 0xFF0000FF);
            ImGui.Text("(Invalid snapshot name.)");
            ImGui.PopStyleColor();
        }

        ImGui.Spacing();

        // Input snapshot description
        ImGui.InputTextMultiline("Snapshot Description", ref _snapshotDescriptionBuf, 1024);
        ImGui.Dummy(widgetSpacing);

        // Options of contained saving files
        ImGui.BeginGroup();
        ImGui.Checkbox("Rule Parameter", ref _containsRuleParameter);
        ImGui.Checkbox("Simulation Setting", ref _containsSimulationSetting);
        ImGui.Checkbox("Particle Snapshot", ref _containsParticleSnapshot);
        ImGui.EndGroup();
        ImGui.SameLine(style.WindowPadding.X + ImGui.CalcItemWidth() + style.ItemSpacing.X);
        ImGui.Text("Contained Files");

        ImGui.PopStyleVar();

        bool containsAnyExportingFile = _containsRuleParameter
            || _containsSimulationSetting
            || _containsParticleSnapshot;

        // Displays warning message if user does not select any exporting file
        if (!containsAnyExportingFile)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, 0xFF0000FF);
            ImGui.Text("(Must select at least 1 contained file.)");
            ImGui.PopStyleColor();
        }

        ImGui.Dummy(widgetSpacing);

        // Display the saving path
        _savingFilepath = isSnapshotNameValid
            ? string.Format(_savingFilepathTemplate, _snapshotNameBuf)
            : string.Format(_savingFilepathTemplate, '?');
        ImGui.PushTextWrapPos(ImGui.GetContentRegionAvail().X);
        ImGui.TextDisabled(_savingFilepath);
        ImGui.PopTextWrapPos();

        ImGui.Spacing();

        // Save button
        NumVector2 btnSize = new((ImGui.GetContentRegionAvail().X - style.ItemSpacing.X) * 0.5f, 0);
        ImGui.BeginDisabled(!isSnapshotNameValid || !containsAnyExportingFile || _savingWorkRequested);
        if (ImGui.Button($"{(char)Icon.Save} Save", btnSize))
        {
            /*
             * The saving work is actually activated on the next rendering.
             * Do not evaluate _presenter.SavingWorkStatus right after _presenter.RequestSavingSnapshot().
             */
            _savingWorkRequested = true;
            _savingWorkStatus = SnapshotIOWorkStatus.Running;
            _presenter.RequestSavingSnapshot(
                _snapshotNameBuf,
                _snapshotDescriptionBuf,
                _containsRuleParameter,
                _containsSimulationSetting,
                _containsParticleSnapshot);
        }
        ImGui.EndDisabled();

        // Cancel button
        ImGui.SameLine();
        if (ImGui.Button($"{(char)Icon.Close} Cancel", btnSize))
        {
            ClosePopupWindow();
        }

        // Show error tip
        if (_savingErrorInfo is not null)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, 0xFF0000FF);
            ImGui.TextWrapped("(Save snapshot failed.)");
            ImGui.PopStyleColor();
        }

        ImGui.Spacing();
        ImGui.SeparatorText("Errors");
        ImGui.Spacing();

        // Try to render errors of saving work
        switch (_savingWorkStatus)
        {
            case SnapshotIOWorkStatus.Succeeded:
                ClosePopupWindow();
                break;
            case SnapshotIOWorkStatus.Failed:
                RenderErrors();
                break;
            default:
                ImGui.TextDisabled("None");
                break;
        }
    }

    private void RenderErrors()
    {
        if (_savingErrorInfo is not null)
        {
            _errorRenderer.RenderSingle("SavingError", _savingErrorInfo);
        }
    }

    private void GetCurrentStates()
    {
        /*
         * Check saving work status.
         * Update _savingWorkResult state if the saving work is completed.
         */
        if (_savingWorkRequested && _presenter.IsSavingWorkCompleted)
        {
            _savingWorkStatus = _presenter.SavingWorkStatus;
            _savingWorkRequested = false;

            if (_savingWorkStatus == SnapshotIOWorkStatus.Failed)
            {
                _savingErrorInfo = _presenter.GetSavingErrorInfo();
            }
            else
            {
                _savingErrorInfo = null;
            }
        }
    }

    /// <summary>
    /// This method can only be invoked between ImGui.BeginPopupModal() and ImGui.EndPopup().
    /// </summary>
    private void ClosePopupWindow()
    {
        // To play safe, set _isOpen to false after ImGui.CloseCurrentPopup()
        ImGui.CloseCurrentPopup();
        _isOpen = false;
    }
}
