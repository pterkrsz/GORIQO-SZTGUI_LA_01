using CommunityToolkit.Mvvm.DependencyInjection;
using GORIQO_SZTGUI_LA_01.Logic;
using GORIQO_SZTGUI_LA_01.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace GORIQO_SZTGUI_LA_01;

public partial class App : Application
{
    public App()
    {
        Ioc.Default.ConfigureServices(
            new ServiceCollection()
                .AddSingleton<IInverterLogic, InverterLogic>()
                .AddSingleton<ISettingsService, SettingsService>()
                .AddSingleton<IDataSimulator>(sp =>
                    new DummyDataSimulator(sp.GetRequiredService<IInverterLogic>()))
                .BuildServiceProvider()
        );
    }
}
