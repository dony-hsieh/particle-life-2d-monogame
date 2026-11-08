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
    private readonly IAppDataPaths _appDataPaths;
    private readonly ISnapshotIOState _snapshotIOState;

    public int WindowWidth => _graphicsDevice.Viewport.Width;
    public int WindowHeight => _graphicsDevice.Viewport.Height;

    public string SnapshotDirectoryPath => _appDataPaths.SnapshotDirectory;

    public IReadOnlyList<SnapshotZipFileInfo> SnapshotFileInfos => _snapshotIOState.FileInfos;

    public string SnapshotNamePreview => _snapshotIOState.Preview?.Name ?? "";
    public string SnapshotDescriptionPreview => _snapshotIOState.Preview?.Description ?? "";

    public bool ContainingRuleParameterPreview
        => !string.IsNullOrWhiteSpace(_snapshotIOState.Preview?.ContainedFilename.RuleParameter);
    public bool ContainingSimulationSettingPreview
        => !string.IsNullOrWhiteSpace(_snapshotIOState.Preview?.ContainedFilename.SimulationSetting);
    public bool ContainingParticleSnapshotPreview
        => !string.IsNullOrWhiteSpace(_snapshotIOState.Preview?.ContainedFilename.ParticleSnapshot);

    public int ListingWorkUpdatedId => _snapshotIOState.ListingWorkUpdatedId;
    public int PreviewWorkUpdatedId => _snapshotIOState.PreviewWorkUpdatedId;
    public SnapshotIOWorkStatus LoadingWorkStatus => _snapshotIOState.LoadingWorkStatus;
    public bool IsLoadingWorkCompleted
        => LoadingWorkStatus == SnapshotIOWorkStatus.Succeeded || LoadingWorkStatus == SnapshotIOWorkStatus.Failed;

    public SnapshotZipLoaderPresenter(GraphicsDevice graphicsDevice,
                                      ICommandSender appCommandSender,
                                      IAppDataPaths appDataPaths,
                                      ISnapshotIOState snapshotIOState)
    {
        _graphicsDevice = graphicsDevice;
        _appCommandSender = appCommandSender;
        _appDataPaths = appDataPaths;
        _snapshotIOState = snapshotIOState;
    }

    public ErrorRenderingInfo? GetListingErrorInfo()
    {
        if (_snapshotIOState.ListingError is not FileIOError listingError)
        {
            return null;
        }

        return ErrorRenderingInfo.Create(listingError);
    }

    public ErrorRenderingInfo? GetPreviewErrorInfo()
    {
        if (_snapshotIOState.PreviewError is not FileIOError previewError)
        {
            return null;
        }

        return ErrorRenderingInfo.Create(previewError);
    }

    public ErrorRenderingInfo? GetLoadingErrorInfo()
    {
        if (_snapshotIOState.LoadingError is not FileIOError loadingError)
        {
            return null;
        }

        return ErrorRenderingInfo.Create(loadingError);
    }

    public ErrorRenderingInfo[]? GetValidationErrorInfos()
    {
        if (_snapshotIOState.ValidationErrors is not IReadOnlyList<SnapshotValidationError> validationErrors)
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
