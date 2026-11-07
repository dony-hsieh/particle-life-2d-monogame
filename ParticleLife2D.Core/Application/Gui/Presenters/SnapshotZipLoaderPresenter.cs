using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.Core.Application.Gui.ErrorRendering;
using ParticleLife2D.Core.Application.SnapshotTools.Results;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class SnapshotZipLoaderPresenter
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly ICommandSender _appCommandSender;
    private readonly IAppState _appState;

    public int WindowWidth => _graphicsDevice.Viewport.Width;
    public int WindowHeight => _graphicsDevice.Viewport.Height;

    public string SnapshotDirectoryPath => _appState.AppDataPaths.SnapshotDirectory;

    public IReadOnlyList<SnapshotZipFileInfo> SnapshotFileInfos => _appState.SnapshotIOState.FileInfos;

    public string SnapshotNamePreview => _appState.SnapshotIOState.Preview?.Name ?? "";
    public string SnapshotDescriptionPreview => _appState.SnapshotIOState.Preview?.Description ?? "";

    public bool ContainingRuleParameterPreview
        => !string.IsNullOrWhiteSpace(_appState.SnapshotIOState.Preview?.ContainedFilename.RuleParameter);
    public bool ContainingSimulationSettingPreview
        => !string.IsNullOrWhiteSpace(_appState.SnapshotIOState.Preview?.ContainedFilename.SimulationSetting);
    public bool ContainingParticleSnapshotPreview
        => !string.IsNullOrWhiteSpace(_appState.SnapshotIOState.Preview?.ContainedFilename.ParticleSnapshot);

    public int ListingWorkUpdatedId => _appState.SnapshotIOState.ListingWorkUpdatedId;
    public int PreviewWorkUpdatedId => _appState.SnapshotIOState.PreviewWorkUpdatedId;
    public SnapshotIOWorkStatus LoadingWorkStatus => _appState.SnapshotIOState.LoadingWorkStatus;
    public bool IsLoadingWorkCompleted
        => LoadingWorkStatus == SnapshotIOWorkStatus.Succeeded || LoadingWorkStatus == SnapshotIOWorkStatus.Failed;

    public SnapshotZipLoaderPresenter(GraphicsDevice graphicsDevice,
                                      ICommandSender appCommandSender,
                                      IAppState appState)
    {
        _graphicsDevice = graphicsDevice;
        _appCommandSender = appCommandSender;
        _appState = appState;
    }

    public ErrorRenderingInfo? GetListingErrorInfo()
    {
        if (_appState.SnapshotIOState.ListingError is not FileIOError listingError)
        {
            return null;
        }

        return ErrorRenderingInfo.Create(listingError);
    }

    public ErrorRenderingInfo? GetPreviewErrorInfo()
    {
        if (_appState.SnapshotIOState.PreviewError is not FileIOError previewError)
        {
            return null;
        }

        return ErrorRenderingInfo.Create(previewError);
    }

    public ErrorRenderingInfo? GetLoadingErrorInfo()
    {
        if (_appState.SnapshotIOState.LoadingError is not FileIOError loadingError)
        {
            return null;
        }

        return ErrorRenderingInfo.Create(loadingError);
    }

    public ErrorRenderingInfo[]? GetValidationErrorInfos()
    {
        if (_appState.SnapshotIOState.ValidationErrors is not IReadOnlyList<SnapshotValidationError> validationErrors)
        {
            return null;
        }

        ErrorRenderingInfo[] infos = new ErrorRenderingInfo[validationErrors.Count];
        for (int i = 0; i < validationErrors.Count; i++)
        {
            infos[i] = ErrorRenderingInfo.Create(validationErrors[i]);
        }

        return infos;
    }

    public bool IsListingWorkUpdated(int currentId)
    {
        return currentId != ListingWorkUpdatedId;
    }

    public bool IsPreviewWorkUpdated(int currentId)
    {
        return currentId != PreviewWorkUpdatedId;
    }

    public void RequestListingSnapshotFileInfos()
    {
        _appCommandSender.Send(new ListSnapshotFileInfosCommand());
    }

    public void RequestLoadingSnapshotPreview(int selectedIndex)
    {
        if (selectedIndex < 0 || selectedIndex >= SnapshotFileInfos.Count)
        {
            return;
        }

        _appCommandSender.Send(new LoadSnapshotPreviewCommand(
            SnapshotFileInfos[selectedIndex].FullPath));
    }

    public void RequestLoadingSnapshot(int selectedIndex)
    {
        if (selectedIndex < 0 || selectedIndex >= SnapshotFileInfos.Count)
        {
            return;
        }

        _appCommandSender.Send(new LoadSnapshotZipCommand(
            SnapshotFileInfos[selectedIndex].FullPath));
    }

    public void NotifyLoaderModalClosed()
    {
        _appCommandSender.Send(new SnapshotZipLoaderModalClosed());
    }
}
