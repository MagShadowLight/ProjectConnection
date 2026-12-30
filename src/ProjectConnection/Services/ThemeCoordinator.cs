using Uno.Extensions.Toolkit;
namespace ProjectConnection.Services;
public sealed class ThemeCoordinator
{
    private readonly object _gate = new();
    private readonly HashSet<IThemeService> _services = [];
    public void Register(IThemeService service)
    {
        lock (_gate)
            _services.Add(service);
    }
    public void Unregister(IThemeService service)
    {
        lock (_gate)
            _services.Remove(service);
    }
    public async Task SetThemeAsync(AppTheme theme)
    {
        IThemeService[] services;
        lock (_gate)
            services = _services.ToArray();
        foreach (var service in services)
            await service.SetThemeAsync(theme);
    }
}
