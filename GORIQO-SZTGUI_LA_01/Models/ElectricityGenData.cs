using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace GORIQO_SZTGUI_LA_01.Models;

public partial class ElectricityGenData : ObservableObject
{
    [ObservableProperty] ObservableCollection<PvChannel> pvChannels = new();
    [ObservableProperty] ObservableCollection<AcPhase> acPhases = new();

    [ObservableProperty] double totalSolarPower = 2.0;
    [ObservableProperty] double outputPower = 2.0;
    [ObservableProperty] double powerFactor = 1.0;
    [ObservableProperty] double dailyProduction = 15.0;
    [ObservableProperty] double cumulativeProduction = 1000.0;
}
