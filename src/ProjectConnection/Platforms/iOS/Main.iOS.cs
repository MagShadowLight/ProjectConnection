using UIKit;
using Uno.UI.Hosting;
using Uno.UI.Composition.WebGpu;
using Uno.UI.Composition.Skia;

namespace ProjectConnection.iOS;

public class EntryPoint
{
    // This is the main entry point of the application.
    public static void Main(string[] args)
    {
        var host = UnoPlatformHostBuilder.Create()
            .App(() => new App())
            .GraphicsBackend(WebGpuBackend.CreateGraphicsProvider())
            .GraphicsBackend(SkiaBackend.CreateGraphicsProvider())
            .UseAppleUIKit()
            .Build();

        host.Run();
    }
}
