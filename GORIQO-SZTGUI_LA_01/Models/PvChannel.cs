using CommunityToolkit.Mvvm.ComponentModel;

namespace GORIQO_SZTGUI_LA_01.Models;

public partial class PvChannel : ObservableObject
{
    [ObservableProperty] string name = "";
    [ObservableProperty] double voltage;
    [ObservableProperty] double current;
    [ObservableProperty] double power;

    public PvChannel(string name, double voltage, double current, double power)
    {
        Name = name;
        Voltage = voltage;
        Current = current;
        Power = power;
    }
}
