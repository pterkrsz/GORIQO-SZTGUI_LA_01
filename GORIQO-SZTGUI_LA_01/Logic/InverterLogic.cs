using GORIQO_SZTGUI_LA_01.Models;
using GORIQO_SZTGUI_LA_01.Services;
using System.Collections.ObjectModel;

namespace GORIQO_SZTGUI_LA_01.Logic;

public class InverterLogic : IInverterLogic
{
    readonly ISettingsService settingsService;

    public InverterInfo Info { get; } = new();
    public ElectricityGenData Generation { get; }
    public GridData Grid { get; } = new();
    public LoadData Load { get; } = new();
    public BatteryData Battery { get; } = new();
    public BatterySetting BatterySetting { get; } = new();

    public InverterLogic(ISettingsService settingsService)
    {
        this.settingsService = settingsService;

        Generation = new ElectricityGenData
        {
            PvChannels = new ObservableCollection<PvChannel>
            {
                new("PV1", 400.0, 5.0, 2.0),
                new("PV2", 0.0,   0.0, 0.0),
                new("PV3", 0.0,   0.0, 0.0),
                new("PV4", 0.0,   0.0, 0.0),
            },
            AcPhases = new ObservableCollection<AcPhase>
            {
                new("R", 230.0, 5.0, "50.00 Hz"),
                new("S", 230.0, 5.0, "50.00 Hz"),
                new("T", 230.0, 5.0, "50.00 Hz"),
            }
        };
    }

    public void OpenSettings() => settingsService.OpenSettings(BatterySetting);
}
