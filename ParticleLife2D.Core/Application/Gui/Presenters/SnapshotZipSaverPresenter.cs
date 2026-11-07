using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.Core.Application.Gui.ErrorRendering;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.IO;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class SnapshotZipSaverPresenter
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly ICommandSender _appCommandSender;
    private readonly IAppState _appState;

    public char[] InvalidFileNameChars { get; }

    public int WindowWidth => _graphicsDevice.Viewport.Width;
    public int WindowHeight => _graphicsDevice.Viewport.Height;

    public string SnapshotDirectoryPath => _appState.AppDataPaths.SnapshotDirectory;

    public SnapshotIOWorkStatus SavingWorkStatus => _appState.SnapshotIOState.SavingWorkStatus;
    public bool IsSavingWorkCompleted
        => SavingWorkStatus == SnapshotIOWorkStatus.Succeeded || SavingWorkStatus == SnapshotIOWorkStatus.Failed;

    public SnapshotZipSaverPresenter(GraphicsDevice graphicsDevice,
                                     ICommandSender appCommandSender,
                                     IAppState appState)
    {
        _graphicsDevice = graphicsDevice;
        _appCommandSender = appCommandSender;
        _appState = appState;

        InvalidFileNameChars = Path.GetInvalidFileNameChars();
    }

    public ErrorRenderingInfo? GetSavingErrorInfo()
    {
        if (_appState.SnapshotIOState.SavingError is not FileIOError savingError)
        {
            return null;
        }

        return ErrorRenderingInfo.Create(savingError);
    }

    public void RequestSavingSnapshot(string snapshotName,
                                      string snapshotDescription,
                                      bool containsRuleParameter,
                                      bool containsSimulationSetting,
                                      bool containsParticleSnapshot)
    {
        _appCommandSender.Send(new SaveSnapshotZipCommand(
            snapshotName,
            snapshotDescription,
            containsRuleParameter,
            containsSimulationSetting,
            containsParticleSnapshot));
    }

    public void NotifySaverModalClosed()
    {
        _appCommandSender.Send(new SnapshotZipSaverModalClosed());
    }

    public bool ValidateSnapshotName(string name)
    {
        return name.AsSpan().IndexOfAny(InvalidFileNameChars.AsSpan()) == -1;
    }
}
