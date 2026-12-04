using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.ErrorRendering;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.FileIO.FileModels;
using System.Collections.Generic;
using Icon = ParticleLife2D.Core.Application.Gui.MaterialSymbolsSharpFont;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class SnapshotZipLoaderView : IGuiView
{
    private readonly SnapshotZipLoaderPresenter _presenter;
    private readonly string _loadingDirectoryPathTemplate;
    private readonly ErrorRenderer _errorRenderer;

    private bool _isOpen;
    private bool _shouldOpen;
    private bool _isLastFrameOpen;

    private bool _listingWorkRequested;
    private bool _previewWorkRequested;
    private bool _loadingWorkRequested;

    private int _listingWorkUpdatedId;
    private int _previewWorkUpdatedId;
    private SnapshotIOWorkStatus _loadingWorkStatus;
    private IReadOnlyList<SnapshotZipFileInfo> _snapshotFileInfos;
    private ErrorRenderingInfo? _listingErrorInfo;
    private ErrorRenderingInfo? _previewErrorInfo;
    private ErrorRenderingInfo? _loadingErrorInfo;
    private ErrorRenderingInfo[]? _validationErrorInfos;

    private string _loadingDirectoryPath;
    private int _selectedIndex;
    private string _snapshotNamePreview;
    private string _snapshotDescriptionPreview;
    private bool _containsRuleParameterFilePreview;
    private bool _containsSimulationSettingFilePreview;
    private bool _containsParticleSnapshotFilePreview;

    public string PopupWindowId { get; set; }

    public SnapshotZipLoaderView(SnapshotZipLoaderPresenter presenter, string popupWindowId)
    {
        _presenter = presenter;

        /*
         * Template arguments:
         * {0} => Directory path.
         */
        _loadingDirectoryPathTemplate = "From \"{0}\"";
        _errorRenderer = new ErrorRenderer();

        _isOpen = false;
        _shouldOpen = false;
        _isLastFrameOpen = false;

        _listingWorkRequested = false;
        _previewWorkRequested = false;
        _loadingWorkRequested = false;

        _listingWorkUpdatedId = 0;
        _previewWorkUpdatedId = 0;
        _loadingWorkStatus = SnapshotIOWorkStatus.Idle;
        _snapshotFileInfos = [];
        _listingErrorInfo = null;
        _previewErrorInfo = null;
        _loadingErrorInfo = null;
        _validationErrorInfos = null;
        _loadingDirectoryPath = "";
        _selectedIndex = -1;
        _snapshotNamePreview = "";
        _snapshotDescriptionPreview = "";
        _containsRuleParameterFilePreview = false;
        _containsSimulationSettingFilePreview = false;
        _containsParticleSnapshotFilePreview = false;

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
            _presenter.NotifyLoaderModalClosed();

            // Clear local references
            _snapshotFileInfos = [];
            _listingErrorInfo = null;
            _previewErrorInfo = null;
            _loadingErrorInfo = null;
            _validationErrorInfos = null;
        }
        _isLastFrameOpen = isPopupOpen;

        // Check the moment when the modal is requested to open
        if (_shouldOpen && !_isOpen)
        {
            ImGui.OpenPopup(PopupWindowId);
            _isOpen = true;
            _shouldOpen = false;

            // Reset variables
            _previewWorkRequested = false;
            _loadingWorkRequested = false;
            _loadingWorkStatus = SnapshotIOWorkStatus.Idle;
            _listingErrorInfo = null;
            _previewErrorInfo = null;
            _loadingErrorInfo = null;
            _validationErrorInfos = null;
            _selectedIndex = -1;
            _snapshotNamePreview = "";
            _snapshotDescriptionPreview = "";
            _containsRuleParameterFilePreview = false;
            _containsSimulationSettingFilePreview = false;
            _containsParticleSnapshotFilePreview = false;

            // Get loading directory path
            _loadingDirectoryPath = string.Format(_loadingDirectoryPathTemplate, _presenter.SnapshotDirectoryPath);

            // Request to load file info list before the modal opened
            _listingWorkRequested = true;
            _presenter.RequestListingSnapshotFileInfos();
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
            // Can close the modal with escape key
            if (ImGui.IsKeyPressed(ImGuiKey.Escape))
            {
                ClosePopupWindow();
            }

            // Can refresh the file info list with F5 key
            if (ImGui.IsKeyPressed(ImGuiKey.F5))
            {
                Refresh();
            }

            RenderPopupWindow();

            ImGui.EndPopup();
        }

        return false;
    }

    private void RenderPopupWindow()
    {
        // Display snapshot sirectory path
        ImGui.PushTextWrapPos(0);
        ImGui.TextDisabled(_loadingDirectoryPath);
        ImGui.PopTextWrapPos();

        ImGui.Spacing();

        // ListBox to list the filenames of snapshot files
        NumVector2 listBoxSize = new(0, ImGui.GetWindowSize().Y * 0.35f);
        if (ImGui.BeginListBox("##SnapshotFilenames", listBoxSize))
        {
            for (int i = 0; i < _snapshotFileInfos.Count; i++)
            {
                if (ImGui.Selectable(_snapshotFileInfos[i].Filename, _selectedIndex == i))
                {
                    _selectedIndex = i;
                    _previewWorkRequested = true;
                    _presenter.RequestLoadingSnapshotPreview(_selectedIndex);
                }
            }

            ImGui.EndListBox();
        }

        // Button group
        NumVector2 groupButtonSize = new(-1, 0);
        ImGui.SameLine();
        ImGui.BeginGroup();
        // Refresh button
        if (ImGui.Button($"{(char)Icon.Refresh} Refresh", groupButtonSize))
        {
            Refresh();
        }
        // Load button
        ImGui.BeginDisabled(_selectedIndex == -1 || _loadingWorkRequested);
        if (ImGui.Button($"{(char)Icon.FileOpen} Load", groupButtonSize))
        {
            /*
             * The loading work is actually activated on the next rendering.
             * Do not evaluate _presenter.LoadingWorkStatus right after _presenter.RequestLoadingSnapshot().
             */
            _loadingWorkRequested = true;
            _loadingWorkStatus = SnapshotIOWorkStatus.Running;
            _presenter.RequestLoadingSnapshot(_selectedIndex);
        }
        ImGui.EndDisabled();
        // Cancel button
        if (ImGui.Button($"{(char)Icon.Close} Cancel", groupButtonSize))
        {
            ClosePopupWindow();
        }
        // Show error tip 
        ImGui.PushStyleColor(ImGuiCol.Text, 0xFF0000FF);
        if (_listingErrorInfo is not null)
        {
            ImGui.TextWrapped("(Failed to list snapshots.)");
        }
        if (_previewErrorInfo is not null)
        {
            ImGui.TextWrapped("(Cannot preview this snapshot.)");
        }
        if (_loadingErrorInfo is not null || _validationErrorInfos is not null)
        {
            ImGui.TextWrapped("(Load snapshot failed.)");
        }
        ImGui.PopStyleColor();
        ImGui.EndGroup();

        ImGui.Spacing();
        ImGui.SeparatorText("Snapshot Info");

        // Snapshot preview table
        if (ImGui.BeginTable("SnapshotPreviewTable", 2, ImGuiTableFlags.BordersInnerH))
        {
            // Setup stretch ratio
            ImGui.TableSetupColumn("ValueColumn", ImGuiTableColumnFlags.WidthStretch, 3.0f);
            ImGui.TableSetupColumn("LabelColumn", ImGuiTableColumnFlags.WidthStretch, 1.0f);

            // Snapshot name preview
            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);
            ImGui.TextWrapped(_snapshotNamePreview);
            ImGui.Spacing();
            ImGui.TableSetColumnIndex(1);
            ImGui.TextWrapped("Name");
            ImGui.Spacing();

            // Snapshot description preview
            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);
            ImGui.Spacing();
            ImGui.TextWrapped(_snapshotDescriptionPreview);
            ImGui.Spacing();
            ImGui.TableSetColumnIndex(1);
            ImGui.Spacing();
            ImGui.TextWrapped("Description");
            ImGui.Spacing();

            // Contained files preview
            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);
            ImGui.PushStyleVar(ImGuiStyleVar.DisabledAlpha, 1.0f);
            ImGui.BeginDisabled();
            ImGui.Spacing();
            ImGui.PushStyleVarX(ImGuiStyleVar.ItemInnerSpacing, 2 * ImGui.GetStyle().ItemInnerSpacing.X);
            ImGui.BeginGroup();
            ImGui.Checkbox("Rule Parameter", ref _containsRuleParameterFilePreview);
            ImGui.Checkbox("Simulation Setting", ref _containsSimulationSettingFilePreview);
            ImGui.Checkbox("Particle Snapshot", ref _containsParticleSnapshotFilePreview);
            ImGui.EndGroup();
            ImGui.PopStyleVar();
            ImGui.EndDisabled();
            ImGui.PopStyleVar();
            ImGui.TableSetColumnIndex(1);
            ImGui.Spacing();
            ImGui.TextWrapped("Contained Files");

            ImGui.EndTable();
        }

        ImGui.Spacing();
        ImGui.SeparatorText("Errors");
        ImGui.Spacing();

        bool noErrors = true;

        // Try to render errors of loading work
        switch (_loadingWorkStatus)
        {
            case SnapshotIOWorkStatus.Succeeded:
                ClosePopupWindow();
                break;
            case SnapshotIOWorkStatus.Failed:
                RenderLoadingWorkErrors();
                noErrors = false;
                break;
            default:
                break;
        }

        // Try to render errors of listing work
        if (_listingErrorInfo is not null)
        {
            _errorRenderer.RenderSingle("ListingError", _listingErrorInfo);
            noErrors = false;
            ImGui.Spacing();
        }

        // Try to render errors of preview work
        if (_previewErrorInfo is not null)
        {
            _errorRenderer.RenderSingle("PreviewError", _previewErrorInfo);
            noErrors = false;
            ImGui.Spacing();
        }

        if (noErrors)
        {
            ImGui.TextDisabled("None");
        }
    }

    private void RenderLoadingWorkErrors()
    {
        if (_loadingErrorInfo is not null)
        {
            _errorRenderer.RenderSingle("LoadingError", _loadingErrorInfo);
            ImGui.Spacing();
        }

        if (_validationErrorInfos is not null)
        {
            TreeNodeOpenFlag openFlag = TreeNodeOpenFlag.None;

            if (ImGui.Button("Extend All"))
            {
                openFlag = TreeNodeOpenFlag.ExtendAll;
            }
            ImGui.SameLine();
            if (ImGui.Button("Fold All"))
            {
                openFlag = TreeNodeOpenFlag.FoldAll;
            }

            _errorRenderer.RenderCollection("Validation Errors", _validationErrorInfos, openFlag);
            ImGui.Spacing();
        }
    }

    private void Refresh()
    {
        _listingErrorInfo = null;
        _previewErrorInfo = null;
        _loadingErrorInfo = null;
        _validationErrorInfos = null;

        _selectedIndex = -1;
        _listingWorkRequested = true;
        _presenter.RequestListingSnapshotFileInfos();
    }

    private void GetCurrentStates()
    {
        /* 
         * Check listing work status.
         * Try to get listing error info if the listing work is updated.
         */
        if (_listingWorkRequested && _presenter.IsListingWorkUpdated(_listingWorkUpdatedId))
        {
            _listingWorkRequested = false;
            _listingWorkUpdatedId = _presenter.ListingWorkUpdatedId;
            _listingErrorInfo = _presenter.GetListingErrorInfo();
            _snapshotFileInfos = _presenter.SnapshotFileInfos;
        }

        /*
         * Check preview work status.
         * Try to get preview error info if the preview work is updated.
         */
        if (_previewWorkRequested && _presenter.IsPreviewWorkUpdated(_previewWorkUpdatedId))
        {
            _previewWorkRequested = false;
            _previewWorkUpdatedId = _presenter.PreviewWorkUpdatedId;
            _previewErrorInfo = _presenter.GetPreviewErrorInfo();

            if (_selectedIndex != -1)
            {
                _snapshotNamePreview = _presenter.SnapshotNamePreview;
                _snapshotDescriptionPreview = _presenter.SnapshotDescriptionPreview;
                _containsRuleParameterFilePreview = _presenter.ContainingRuleParameterPreview;
                _containsSimulationSettingFilePreview = _presenter.ContainingSimulationSettingPreview;
                _containsParticleSnapshotFilePreview = _presenter.ContainingParticleSnapshotPreview;
            }
            else
            {
                _snapshotNamePreview = "";
                _snapshotDescriptionPreview = "";
                _containsRuleParameterFilePreview = false;
                _containsSimulationSettingFilePreview = false;
                _containsParticleSnapshotFilePreview = false;
            }
        }

        /*
         * Check loading work status.
         * Update _loadingWorkResult state if the loading work is completed.
         */
        if (_loadingWorkRequested && _presenter.IsLoadingWorkCompleted)
        {
            _loadingWorkRequested = false;
            _loadingWorkStatus = _presenter.LoadingWorkStatus;

            if (_loadingWorkStatus == SnapshotIOWorkStatus.Failed)
            {
                _loadingErrorInfo = _presenter.GetLoadingErrorInfo();
                _validationErrorInfos = _presenter.GetValidationErrorInfos();
            }
            else
            {
                _loadingErrorInfo = null;
                _validationErrorInfos = null;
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
