using CommunityToolkit.Mvvm.ComponentModel;

namespace GORIQO_SZTGUI_LA_01.Models;

public partial class InverterInfo : ObservableObject
{
    [ObservableProperty] string   serialNumber = "2306086139";
    [ObservableProperty] DateTime systemTime   = DateTime.Now;
}
