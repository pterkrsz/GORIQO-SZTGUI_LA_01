using CommunityToolkit.Mvvm.ComponentModel;

namespace GORIQO_SZTGUI_LA_01.Models;

public partial class GridData : ObservableObject
{
    [ObservableProperty] string gridStatus    = "Purchasing energy";
    [ObservableProperty] double voltageL1     = 230.0;
    [ObservableProperty] double voltageL2     = 230.0;
    [ObservableProperty] double voltageL3     = 230.0;
    [ObservableProperty] double currentL1     = 5.0;
    [ObservableProperty] double currentL2     = 5.0;
    [ObservableProperty] double currentL3     = 5.0;
    [ObservableProperty] double gridFrequency = 50.0;
    [ObservableProperty] double totalGridPower = 1.5;
    [ObservableProperty] double dailyEnergyBuy = 5.0;
}
