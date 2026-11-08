using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Application.Gui.Views;
using ParticleLife2D.Core.Command;

namespace ParticleLife2D.Core.Application.Gui;

public class SnapshotZipIOViewFactory
{
    private readonly GraphicsDevice _graphicsDevice;
    private readonly ICommandSender _appCommandSender;
    private readonly IAppDataPaths _appDataPaths;
    private readonly ISnapshotIOState _snapshotIOState;

    public SnapshotZipIOViewFactory(
        [FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender,
        GraphicsDevice graphicsDevice,
        IAppDataPaths appDataPaths,
        ISnapshotIOState snapshotIOState)
    {
        _graphicsDevice = graphicsDevice;
        _appCommandSender = appCommandSender;
        _appDataPaths = appDataPaths;
        _snapshotIOState = snapshotIOState;
    }

    public SnapshotZipLoaderView CreateLoader(string popupWindowId)
    {
        return new SnapshotZipLoaderView(
            new SnapshotZipLoaderPresenter(_graphicsDevice, _appCommandSender, _appDataPaths, _snapshotIOState),
            popupWindowId);
    }

    public SnapshotZipSaverView CreateSaver(string popupWindowId)
    {
        return new SnapshotZipSaverView(
            new SnapshotZipSaverPresenter(_graphicsDevice, _appCommandSender, _appDataPaths, _snapshotIOState),
            popupWindowId);
    }
}
