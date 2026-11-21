using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Application.Gui.Views;
using ParticleLife2D.Core.Command;

namespace ParticleLife2D.Core.Application.Gui;

public class SnapshotZipIOViewFactory
{
    private readonly ICommandSender _appCommandSender;
    private readonly IAppDataPaths _appDataPaths;
    private readonly ISnapshotIOState _snapshotIOState;

    public SnapshotZipIOViewFactory(
        [FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender,
        IAppDataPaths appDataPaths,
        ISnapshotIOState snapshotIOState)
    {
        _appCommandSender = appCommandSender;
        _appDataPaths = appDataPaths;
        _snapshotIOState = snapshotIOState;
    }

    public SnapshotZipLoaderView CreateLoader(string popupWindowId)
    {
        return new SnapshotZipLoaderView(
            new SnapshotZipLoaderPresenter(_appCommandSender, _appDataPaths, _snapshotIOState),
            popupWindowId);
    }

    public SnapshotZipSaverView CreateSaver(string popupWindowId)
    {
        return new SnapshotZipSaverView(
            new SnapshotZipSaverPresenter(_appCommandSender, _appDataPaths, _snapshotIOState),
            popupWindowId);
    }
}
