using ParticleLife2D.Core.Application.Gui.Views;
using ParticleLife2D.Core.Simulation;
using ParticleLife2D.Core.Application.Gui.Presenters;

namespace ParticleLife2D.Core.Application.Gui;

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
