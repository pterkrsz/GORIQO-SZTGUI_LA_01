using CommunityToolkit.Mvvm.ComponentModel;

namespace GORIQO_SZTGUI_LA_01.Models;

public partial class BatteryData : ObservableObject
{
    [ObservableProperty] string batteryStatus = "Charging";
    [ObservableProperty] string batteryType = "Lithium";
    [ObservableProperty] double voltage = 50.0;
    [ObservableProperty] double current1 = 5.0;
    [ObservableProperty] double power = 250;
    [ObservableProperty] int    soc = 75;
    [ObservableProperty] double dailyChargingEnergy = 5.0;
    [ObservableProperty] double ratedCapacity = 200;
    [ObservableProperty] double batteryTemperature = 25.0;
}
