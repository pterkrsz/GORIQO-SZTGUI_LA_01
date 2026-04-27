using GORIQO_SZTGUI_LA_01.Logic;
using System.Windows.Threading;

namespace GORIQO_SZTGUI_LA_01.Services;

public class DummyDataSimulator : IDataSimulator
{
    readonly IInverterLogic logic;
    readonly DispatcherTimer timer;
    readonly Random rng = new();
    int tickCount;

    public DummyDataSimulator(IInverterLogic logic)
    {
        this.logic = logic;
        timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        timer.Tick += OnTick;
    }

    public void Start() => timer.Start();
    public void Stop()  => timer.Stop();

    void OnTick(object? sender, EventArgs e)
    {
        tickCount++;
        logic.Info.SystemTime = DateTime.Now;

        // PV napelem 
        var pv1 = logic.Generation.PvChannels[0];
        pv1.Voltage = Jitter(400.0, 5.0);
        pv1.Current = Jitter(5.0,   0.2);
        pv1.Power   = Math.Round(pv1.Voltage * pv1.Current / 1000.0, 2);

        // AC fazisok
        foreach (var phase in logic.Generation.AcPhases)
        {
            phase.Voltage = Jitter(230.0, 1.5);
            phase.Current = Jitter(5.0,   0.3);
        }

        // Grid
        logic.Grid.VoltageL1 = Jitter(230.0, 1.0);
        logic.Grid.VoltageL2 = Jitter(230.0, 1.0);
        logic.Grid.VoltageL3 = Jitter(230.0, 1.0);
        logic.Grid.CurrentL1 = Jitter(5.0,   0.3);
        logic.Grid.CurrentL2 = Jitter(5.0,   0.3);
        logic.Grid.CurrentL3 = Jitter(5.0,   0.3);
        logic.Grid.TotalGridPower = Jitter(1.5, 0.05);
        logic.Grid.DailyEnergyBuy = Math.Round(logic.Grid.DailyEnergyBuy + 0.01, 2);

        // Load
        logic.Load.TotalConsumptionPower = Jitter(1.5, 0.1);
        logic.Load.DailyConsumption      = Math.Round(logic.Load.DailyConsumption + 0.01, 2);

        // Battery
        logic.Battery.Voltage = Jitter(50.0, 0.2);
        logic.Battery.Power   = Jitter(250,  10);
        if (tickCount % 5 == 0 && logic.Battery.Soc < 100)
            logic.Battery.Soc++;
    }

    double Jitter(double baseVal, double range) =>
        Math.Round(baseVal + (rng.NextDouble() * 2 - 1) * range, 2);
}
