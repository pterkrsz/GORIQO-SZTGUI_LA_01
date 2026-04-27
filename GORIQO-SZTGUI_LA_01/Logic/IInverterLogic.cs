using GORIQO_SZTGUI_LA_01.Models;

namespace GORIQO_SZTGUI_LA_01.Logic;

public interface IInverterLogic
{
    InverterInfo Info { get; }
    ElectricityGenData Generation { get; }
    GridData Grid { get; }
    LoadData Load { get; }
    BatteryData Battery { get; }
    BatterySetting BatterySetting { get; }

    void OpenSettings();
}
