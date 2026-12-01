using Microsoft.Extensions.Logging;
using MixPlayMobile.Services;

namespace MixPlayMobile;

// The bonus: a phone app that is one more View layer on top of the SAME API (and the same Model).
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

        // The Android emulator reaches the computer at 10.0.2.2; on Windows it is localhost.
        // 5214 is the port of MixPlayAPI (see its launchSettings.json).
        // On a real phone: the computer's IP address on the same Wi-Fi, for example http://192.168.1.20:5214/
        string apiUrl;
        if (DeviceInfo.Platform == DevicePlatform.Android)
        {
            apiUrl = "http://10.0.2.2:5214/";
        }
        else
        {
            apiUrl = "http://localhost:5214/";
        }
        builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(apiUrl) });
        builder.Services.AddSingleton<MobileSession>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
