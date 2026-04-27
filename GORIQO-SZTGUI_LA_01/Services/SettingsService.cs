using GORIQO_SZTGUI_LA_01.Models;
using GORIQO_SZTGUI_LA_01.ViewModels;

namespace GORIQO_SZTGUI_LA_01.Services;

public class SettingsService : ISettingsService
{
    public void OpenSettings(BatterySetting setting)
    {
        var vm = new SettingsWindowViewModel(setting);
        var window = new SettingsWindow { DataContext = vm };
        window.ShowDialog();
    }
}
