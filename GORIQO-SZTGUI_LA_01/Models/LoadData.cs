using CommunityToolkit.Mvvm.ComponentModel;

namespace GORIQO_SZTGUI_LA_01.Models;

public partial class LoadData : ObservableObject
{
    [ObservableProperty] double voltageL1 = 230.0;
    [ObservableProperty] double voltageL2 = 230.0;
    [ObservableProperty] double voltageL3 = 230.0;
    [ObservableProperty] double powerL1 = 500;
    [ObservableProperty] double powerL2 = 500;
    [ObservableProperty] double powerL3 = 500;
    [ObservableProperty] double totalConsumptionPower = 1.5;
    [ObservableProperty] double dailyConsumption = 10.0;
}
