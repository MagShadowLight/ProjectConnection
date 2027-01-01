using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Windows.Globalization;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Dispatching;
using ProjectConnection.Backup.Interfaces;
using ProjectConnection.Backup.Services;
using ProjectConnection.Core.Actions;
using ProjectConnection.Core.Services;
using ProjectConnection.Helpers;
using ProjectConnection.Services;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;
using ProjectConnection.Themes;
using Uno.Resizetizer;

namespace ProjectConnection;

public partial class App : Application
{
    /// <summary>
    /// Initializes the singleton application object. This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        this.InitializeComponent();
    }
    
    internal static DispatcherQueue? MainDispatcherQueue { get; private set; }
    protected Window? MainWindow { get; private set; }
    protected IHost? Host { get; private set; }

    internal void SetBackupProtectionDialogXamlRoot(XamlRoot xamlRoot)
    {
        var host = Host ?? throw new InvalidOperationException("The app host has not been initialized.");
        host.Services.GetRequiredService<BackupProtectionDialogService>().SetXamlRoot(xamlRoot);
    }

    internal void SetPasswordDialogXamlRoot(XamlRoot xamlRoot)
    {
        var host = Host ?? throw new InvalidOperationException("The app host has not been initialized.");
        host.Services.GetRequiredService<PasswordDialogService>().SetXamlRoot(xamlRoot);
    }

    internal void SetConfirmationDialogXamlRoot(XamlRoot xamlRoot)
    {
        var host = Host ?? throw new InvalidOperationException("The app host has not been initialized.");
        host.Services.GetRequiredService<ConfirmationDialogService>().SetXamlRoot(xamlRoot);
    }

    [SuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "Uno.Extensions APIs are used in a way that is safe for trimming in this template context.")]
    protected async override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Console.WriteLine("Initialize files");
        await DatabaseBootstrapper.InitializeAsync();
        Console.WriteLine("Initialize files done");
        var profile = await new JsonStore<Profile>("profile.json").LoadAsync(CancellationToken.None);
        AccentThemes.Apply(profile?.AccentColor);
        FontThemes.ApplyScale(profile?.FontScalePercent ?? 100, profile?.FontFamilyId);
        string[] supportedLanguages = ["en", "es", "fr", "pt-BR"];
        if (profile?.Language is { } language &&
            supportedLanguages.Contains(language, StringComparer.OrdinalIgnoreCase))
        {
            var culture = CultureInfo.GetCultureInfo(language);
            ApplicationLanguages.PrimaryLanguageOverride = culture.Name;
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = culture;
        }
        
        Console.WriteLine("building app");
        var builder = this.CreateBuilder(args)
            // Add navigation support for toolkit controls such as TabBar and NavigationView
            .UseToolkitNavigation()
            .Configure(host => host
#if DEBUG
                // Switch to Development environment when running in DEBUG
                .UseEnvironment(Environments.Development)
#endif
                .UseLogging(configure: (context, logBuilder) =>
                {
                    // Configure log levels for different categories of logging
                    logBuilder
                        .SetMinimumLevel(
                            context.HostingEnvironment.IsDevelopment() ?
                                LogLevel.Information :
                                LogLevel.Warning)

                        // Default filters for core Uno Platform namespaces
                        .CoreLogLevel(LogLevel.Warning);

                    // Uno Platform namespace filter groups
                    // Uncomment individual methods to see more detailed logging
                    //// Generic Xaml events
                    //logBuilder.XamlLogLevel(LogLevel.Debug);
                    //// Layout specific messages
                    //logBuilder.XamlLayoutLogLevel(LogLevel.Debug);
                    //// Storage messages
                    //logBuilder.StorageLogLevel(LogLevel.Debug);
                    //// Binding related messages
                    //logBuilder.XamlBindingLogLevel(LogLevel.Debug);
                    //// Binder memory references tracking
                    //logBuilder.BinderMemoryReferenceLogLevel(LogLevel.Debug);
                    //// DevServer and HotReload related
                    //logBuilder.HotReloadCoreLogLevel(LogLevel.Information);
                    //// Debug JS interop
                    //logBuilder.WebAssemblyLogLevel(LogLevel.Debug);

                }, enableUnoLogging: true)
                .UseSerilog(consoleLoggingEnabled: true, fileLoggingEnabled: true)
                .UseConfiguration(configure: configBuilder =>
                    configBuilder
                        .EmbeddedSource<App>()
                        .Section<AppConfig>()
                )
                // Enable localization (see appsettings.json for supported languages)
                .UseLocalization()
                .ConfigureServices((context, services) =>
                {
                    // TODO: Register your services
                    services.AddDbContextFactory<AACDBContext>(o =>
                        o.UseSqlite($"Data Source={ProjectConnectionFilePaths.DatabasePath}"));
                    services.AddTransient<ButtonService>();
                    services.AddTransient<PageService>();
                    services.AddTransient<ActionDispatcher>();
                    services.AddTransient<DispatchHelpers>();
                    services.AddSingleton<BackupProtectionDialogService>();
                    services.AddSingleton<PasswordDialogService>();
                    services.AddSingleton<ConfirmationDialogService>();
                    services.AddSingleton<IConfirmationDialogService>(provider =>
                        provider.GetRequiredService<ConfirmationDialogService>());
                    services.AddSingleton<SettingsWindowService>();
                    services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
                    services.AddTransient<LocalBackupService>();
                    services.AddSingleton<ThemeCoordinator>();
                    //services.AddSingleton<IMyService, MyService>();
                })
                .UseNavigation(ReactiveViewModelMappings.ViewModelMappings, RegisterRoutes)
            );
        MainWindow = builder.Window;
        MainDispatcherQueue = MainWindow.DispatcherQueue;
        MainWindow.Activate();

        #if DEBUG
        MainWindow.UseStudio();
#endif
                MainWindow.SetWindowIcon();
                
        Console.WriteLine("building app done");
        var host = await builder.NavigateAsync<Shell>();
        Host = host;
        var mainThemeService = MainWindow.GetThemeService();
        var themeCoordinator = host.Services.GetRequiredService<ThemeCoordinator>();
        themeCoordinator.Register(mainThemeService);
        await themeCoordinator.SetThemeAsync(Theme.Parse(profile?.Theme));

        if (MainWindow is { } mainWindow)
        {
            host.Services
                .GetRequiredService<SettingsWindowService>()
                .SetMainWindow(mainWindow);
        }
    }

    private static void RegisterRoutes(IViewRegistry views, IRouteRegistry routes)
    {
        views.Register(
            new ViewMap(ViewModel: typeof(ShellModel)),
            new ViewMap<MainPage, MainModel>(),
            new ViewMap<SettingPage, MainModel>(),
            new ViewMap<AboutPage, MainModel>()
        );

        routes.Register(
            new RouteMap("", View: views.FindByViewModel<ShellModel>(),
                Nested:
                [
                    new ("Main", View: views.FindByViewModel<MainModel>(), IsDefault:true),
                    new ("Setting", View: views.FindByView<SettingPage>()),
                    new ("About", View: views.FindByView<AboutPage>())
                ]
            )
        );
    }
}
