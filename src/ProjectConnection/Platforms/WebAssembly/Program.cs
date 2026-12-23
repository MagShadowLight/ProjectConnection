using Uno.UI.Hosting;
using Uno.UI.Composition.WebGpu;
using Uno.UI.Composition.Skia;

namespace ProjectConnection;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = UnoPlatformHostBuilder.Create()
            .App(() => new App())
            .GraphicsBackend(WebGpuBackend.CreateGraphicsProvider())
            .GraphicsBackend(SkiaBackend.CreateGraphicsProvider())
            .UseWebAssembly()
            .Build();

        await host.RunAsync();
    }
}