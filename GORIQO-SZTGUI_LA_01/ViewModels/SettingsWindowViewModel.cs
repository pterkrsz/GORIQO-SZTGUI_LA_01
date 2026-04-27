using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GORIQO_SZTGUI_LA_01.Models;
using System.Windows;

namespace GORIQO_SZTGUI_LA_01.ViewModels;

public partial class SettingsWindowViewModel : ObservableObject
{
    public BatterySetting BatterySetting { get; }

    public List<string> Sections { get; } = new()
    {
        "Battery Setting",
    };

    [ObservableProperty] string selectedSection = "Battery Setting";

    public SettingsWindowViewModel(BatterySetting setting)
    {
        BatterySetting = setting;
    }

    [RelayCommand]
    void Save(Window window)
    {
        window.DialogResult = true;
    }
}
