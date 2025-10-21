using Microsoft.Extensions.Logging;
using Shiny;
using Shiny.BluetoothLE;

namespace ShinyBleIssue;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UsePrism(prism =>
            {
                prism.RegisterTypes(container =>
                {
                    container.RegisterSingleton<IBleDelegate, BleLifecycleDelegate>();
                });
            })
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .UseShiny();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddBluetoothLE<BleLifecycleDelegate>();

        return builder.Build();
    }
}
