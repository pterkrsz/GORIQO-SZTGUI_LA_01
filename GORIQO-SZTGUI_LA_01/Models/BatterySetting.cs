using CommunityToolkit.Mvvm.ComponentModel;

namespace GORIQO_SZTGUI_LA_01.Models;

public partial class BatterySetting : ObservableObject
{
    [ObservableProperty] string battType = "BMS Lithium Batt";
    [ObservableProperty] int batteryCapacity = 200;
    [ObservableProperty] int maxACharge = 90;
    [ObservableProperty] int maxADischarge = 90;
    [ObservableProperty] int battShutdownPercent = 15;
    [ObservableProperty] int battRestartPercent = 40;
    [ObservableProperty] int battLowPercent = 25;
    [ObservableProperty] string activateBattery = "Disable";
    [ObservableProperty] int lithiumMode = 0;
    [ObservableProperty] string gridCharge = "Disable";
    [ObservableProperty] string genCharge = "Disable";
    [ObservableProperty] string gridSignal = "Enable";
    [ObservableProperty] string genSignal = "Disable";
    [ObservableProperty] double genMaxRunTime = 24.0;
    [ObservableProperty] double genDownTime = 0.0;
    [ObservableProperty] double battChargeEfficiency = 99.0;
    [ObservableProperty] int battResistance = 25;
    [ObservableProperty] string genForce = "Disable";
}
