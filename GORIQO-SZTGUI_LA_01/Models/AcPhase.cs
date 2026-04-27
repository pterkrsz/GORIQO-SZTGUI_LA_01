using CommunityToolkit.Mvvm.ComponentModel;

namespace GORIQO_SZTGUI_LA_01.Models;

public partial class AcPhase : ObservableObject
{
    [ObservableProperty] string name = "";
    [ObservableProperty] double voltage;
    [ObservableProperty] double current;
    [ObservableProperty] string frequency = "--";

    public AcPhase(string name, double voltage, double current, string frequency)
    {
        Name = name;
        Voltage = voltage;
        Current = current;
        Frequency = frequency;
    }
}
