using ParticleLife2D.DesktopGL.Application.Gui.Presenters;
using ParticleLife2D.DesktopGL.Application.Gui.Views;
using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Application.Gui;

public class ParticleTypePopupPickerViewFactory
{
    private readonly ISpaceState _space;

    public ParticleTypePopupPickerViewFactory(ISpaceState space)
    {
        _space = space;
    }

    public ParticleTypePopupPickerView Create(string popupWindowId, string triggerButtonLabel, bool allowRandomType = true)
    {
        return new ParticleTypePopupPickerView(
            new ParticleTypePopupPickerPresenter(_space), popupWindowId, triggerButtonLabel, allowRandomType);
    }
}
