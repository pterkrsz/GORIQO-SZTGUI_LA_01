using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;
using GORIQO_SZTGUI_LA_01.Logic;
using GORIQO_SZTGUI_LA_01.Models;
using GORIQO_SZTGUI_LA_01.Services;

namespace GORIQO_SZTGUI_LA_01.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    readonly IInverterLogic logic;
    readonly IDataSimulator simulator;

    public InverterInfo Info => logic.Info;
    public ElectricityGenData Generation => logic.Generation;
    public GridData Grid => logic.Grid;
    public LoadData Load => logic.Load;
    public BatteryData Battery => logic.Battery;
    public BatterySetting BatterySetting => logic.BatterySetting;

    public MainWindowViewModel()
    {
        logic = Ioc.Default.GetRequiredService<IInverterLogic>();
        simulator = Ioc.Default.GetRequiredService<IDataSimulator>();
        simulator.Start();
    }

    [RelayCommand]
    void OpenSettings() => logic.OpenSettings();
}
