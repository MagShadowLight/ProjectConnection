using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Windows.Storage.Pickers;
using Windows.UI;
using CommunityToolkit.Mvvm.Messaging;
using ProjectConnection.Backup.Services;
using ProjectConnection.Core.Actions;
using ProjectConnection.Core.Services;
using ProjectConnection.Helpers;
using ProjectConnection.Messages;
using ProjectConnection.Options;
using ProjectConnection.Services;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;
using ProjectConnection.Themes;
using Uno.Toolkit.UI;
using AacButton = ProjectConnection.Storage.Models.Button;
using Page = ProjectConnection.Storage.Models.Page;

namespace ProjectConnection.Presentation;

public partial record MainModel
{
    // Dependency properties
    private readonly INavigator _navigator;
    private readonly ButtonService _buttonService;
    private readonly PageService _pageService;
    private readonly ActionDispatcher _actionDispatcher;
    private readonly ILogger<MainModel> _logger;
    private readonly DispatchHelpers _dispatchHelpers;
    private readonly SettingsWindowService _settingsWindowService;
    private readonly IMessenger _messenger;
    private readonly LocalBackupService _localBackupService;
    private readonly BackupProtectionDialogService _backupProtectionDialogService;
    private readonly PasswordDialogService _passwordDialogService;
    private readonly IConfirmationDialogService _confirmationDialogService;
    private readonly ThemeCoordinator _themeService;
    private readonly ILocalizationService _localizationService;
    private readonly IStringLocalizer _localizer;
    // Windows
    private Window _settingWindow;
    private JsonStore<Profile> _profile = new JsonStore<Profile>("profile.json");
    public MainModel(
        IStringLocalizer localizer,
        IOptions<AppConfig> appInfo,
        INavigator navigator,
        ButtonService buttonService,
        PageService pageService,
        ActionDispatcher actionDispatcher,
        ILogger<MainModel> logger,
        DispatchHelpers dispatchHelpers,
        SettingsWindowService settingsWindowService,
        IMessenger messenger,
        LocalBackupService localBackupService,
        BackupProtectionDialogService backupProtectionDialogService,
        PasswordDialogService passwordDialogService,
        IConfirmationDialogService confirmationDialogService,
        ThemeCoordinator themeService,
        ILocalizationService localizationService)
    {
        Title = "Main";
        Title += $" - {localizer["ApplicationName"]}";
        Title += $" - {appInfo?.Value?.Environment}";
        AppName = appInfo?.Value?.AppName;
        AppVersion = appInfo?.Value?.AppVersion;
        _buttonService = buttonService;
        _pageService = pageService;
        _actionDispatcher = actionDispatcher;
        _logger = logger;
        _navigator = navigator;
        _dispatchHelpers = dispatchHelpers;
        _settingsWindowService = settingsWindowService;
        _messenger = messenger;
        _messenger.Register<MainModel, SettingsChangedMessage>(this, static (r, m) => r.OnProfileSettingsChanged(m.Profile));
        _localBackupService = localBackupService;
        _backupProtectionDialogService = backupProtectionDialogService;
        _passwordDialogService = passwordDialogService;
        _confirmationDialogService = confirmationDialogService;
        _themeService = themeService;
        _localizationService = localizationService;
        _localizer = localizer;
        _logger.LogInformation("MainModel created: {Id}",
            System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this));
    }

    
    private Stack<Page> _backPage = new Stack<Page>();
    private Stack<Page> _forwardPage = new Stack<Page>();
    private Page? _lastPage;
    public string? AppName { get; }
    public string? AppVersion { get; }
    public string? Title { get; }
    public IState<bool> IsNotBackup => State.Value(this, () => true);
    
    public IState<String> Message => State.Value(this, () => "");
    public IState<String> SettingMessage => State.Value(this, () => "");
    
    
    public IState<bool> IsDrawerOpen => State.Value(this, () => false);
    public IState<string> BackupStatus => State.Value(this, () => string.Empty);
    public IState<Color> AccentColor => State.Async(this, async ct =>
    {
        var profile = await _profile.LoadAsync(ct);
        
        return AccentHex.Parse(profile?.AccentColor) is var (r, g, b) 
        ? Color.FromArgb(255, r, g, b)
        : Color.FromArgb(255, 0x59, 0x46, 0xD2);
    });

    public IState<DrawerOpenDirection> SelectedDrawerLocation => State.Async(this, async ct =>
    {
        var json = await _profile.LoadAsync(ct);
        if (json is null)
            return DrawerOpenDirection.Right;
        return json.DrawerOpenDirection is int value &&
               Enum.IsDefined(typeof(DrawerOpenDirection), value)
            ? (DrawerOpenDirection)value
            : DrawerOpenDirection.Right;
    });
    
    public IFeed<ButtonPlacement> Button => Feed.Async(async ct => await _buttonService.GetById(ct, Guid.Parse("0929a951-88c4-4f97-8d8f-cd839e257fc8")));

    public IState<Page> Page => State.Async(this, async ct =>
    {
        var profile = await _profile.LoadAsync(ct);
        var pages = await Pages;
        if (profile is null || profile.HomePageId is null)
            return null;
        _lastPage = pages.FirstOrDefault(page => page.Id.Equals(profile.HomePageId.Value));
        return _lastPage;
    });

    public IState<Page> HomePage => State.Async(this, async ct =>
    {
        var profile = await _profile.LoadAsync(ct);
        var pages = await HomePages;
        if (profile is null || profile.HomePageId is null)
            return null;
        var page = pages.FirstOrDefault(page => page.Id.Equals(profile.HomePageId.Value));
        return page;
    });
    public IListFeed<DrawerLocationOptions> DrawerLocations => ListFeed.Async(_ => ValueTask.FromResult<IImmutableList<DrawerLocationOptions>>(
        ImmutableList.Create(
            new DrawerLocationOptions(DrawerOpenDirection.Right, "Left"), 
            new DrawerLocationOptions(DrawerOpenDirection.Left, "Right"), 
            new DrawerLocationOptions(DrawerOpenDirection.Down, "Top"), 
            new DrawerLocationOptions(DrawerOpenDirection.Up, "Bottom"))));
    
    public IListFeed<Page> Pages => ListFeed.Async(async ct => (await _pageService.GetAll(ct)).ToImmutableList());
    public IListFeed<Page> HomePages => ListFeed.Async(async ct => (await _pageService.GetAll(ct)).ToImmutableList());
    
    public IState<ImmutableList<ButtonPlacement>> Buttons => State.Async(this, async ct =>
    {
        var page = await Page;
        return await LoadButtons(page, ct);
    });

    public IListFeed<FontChoice> FontChoices =>
        ListFeed.Async(async ct => FontThemes.FontOptions).Selection(SelectedFont);
    public IState<FontChoice> SelectedFont => State<FontChoice>.Async(this, async ct =>
    {
        var profile = await _profile.LoadAsync(ct);
        return FontThemes.FontOptions.FirstOrDefault(font => font.Id.Equals(profile?.FontFamilyId)) ?? FontThemes.FontOptions[0];
    }).ForEach<FontChoice>(SetFont);
    
    public IListFeed<FontScaleChoice> FontScaleChoices =>
        ListFeed.Async(async ct => FontThemes.FontScaleOptions).Selection(SelectedFontScale);

    public IListFeed<Theme> ThemeChoices =>
        ListFeed.Async(async ct => ThemeChoice.Options);

    public IState<string> SelectedThemeId => State<string>.Async(this, async ct =>
    {
        var profile = await _profile.LoadAsync(ct);
        var savedId = profile?.Theme?.Trim().ToLowerInvariant();
        return ThemeChoice.Options.FirstOrDefault(theme => theme.Selected == savedId)?.Selected
               ?? "system";
    });

    public async ValueTask SetTheme(Theme? choice, CancellationToken ct)
    {
        _logger.LogInformation("Setting theme to {Theme}", choice?.Selected);
        if (choice is null)
            return;

        var profile = await _profile.LoadAsync(ct);
        if (profile is null)
            return;

        profile.Theme = choice.Selected;
        await _profile.SaveAsync(profile, ct);
        await _themeService.SetThemeAsync(choice.Themes);
    }
    public IListFeed<string> AgeGroupChoices => ListFeed.Async(async ct => AgeOptions.AgeGroupOptions);
    public IState<string> SelectedAgeGroup => State<string>.Async(this, async ct =>
    {
        var profile = await _profile.LoadAsync(ct);
        return profile?.AgeGroup ?? Profile.DefaultAgeGroup;
    });
    
    public async ValueTask SetAgeGroup(string ageGroup, CancellationToken ct)
    {
        var profile = await _profile.LoadAsync(ct);
        if (profile is null)
            return;
        profile.AgeGroup = ageGroup;
        await _profile.SaveAsync(profile, ct);
    }

    public IState<FontScaleChoice> SelectedFontScale => State<FontScaleChoice>.Async(this, async ct =>
    {
        var profile = await _profile.LoadAsync(ct);
        return FontThemes.FontScaleOptions.FirstOrDefault(scale => scale.Percent.Equals(profile?.FontScalePercent))
            ?? FontThemes.FontScaleOptions.Single(scale => scale.Percent == 100);
    }).ForEach<FontScaleChoice>(SetFontScale);

    private async ValueTask SetFontScale(FontScaleChoice? scale, CancellationToken ct)
    {
        if (scale is null)
            return;
        var profile = await _profile.LoadAsync(ct);
        if (profile is null)
            return;

        var currentScale = FontThemes.FontScaleOptions.FirstOrDefault(
            option => option.Percent.Equals(profile.FontScalePercent))
            ?? FontThemes.FontScaleOptions.Single(option => option.Percent == 100);
        if (currentScale.Percent == scale.Percent)
            return;

        profile.FontScalePercent = scale.Percent;
        await _profile.SaveAsync(profile, ct);
        await SettingMessage.UpdateAsync(_ => $"Font have been changed. Please restart the app to apply!", CancellationToken.None);
        _messenger.Send(new SettingsChangedMessage(profile));
    }

    public IListFeed<CultureInfo> LanguageChoices =>
        ListFeed.Async(async ct => _localizationService.SupportedCultures.ToImmutableList());
    
    public IState<string> SelectedLanguage => State<string>
        .Async(this, async ct =>
        {
            var profile = await _profile.LoadAsync(ct);
            var helper = new LanguageHelpers(_localizationService);
            return helper.ResolveLanguage(profile?.Language).Name;
        });
    
    public async ValueTask SetLanguage(CultureInfo? selected, CancellationToken ct)
    {
        _logger.LogInformation($"Firing SetLanguage with {selected?.Name}");
        if (selected is null)
            return;
        var culture = _localizationService.SupportedCultures.FirstOrDefault(item =>
            string.Equals(item.Name, selected.Name, StringComparison.OrdinalIgnoreCase));
        if (culture is null)
            return;
        var profile = await _profile.LoadAsync(ct);
        if (profile is null)
            return;
        var helper = new LanguageHelpers(_localizationService);
        var currentLanguage = helper.ResolveLanguage(profile.Language);
        if (string.Equals(currentLanguage.Name, culture.Name, StringComparison.OrdinalIgnoreCase))
            return;
        profile.Language = culture.Name;
        await _profile.SaveAsync(profile, ct);
        await _localizationService.SetCurrentCultureAsync(culture);
        await SettingMessage.UpdateAsync(
            _ => _localizer["LanguageRestartMessage"], ct);
    }

    public async ValueTask TriggerDrawer(CancellationToken ct) => await IsDrawerOpen.UpdateAsync(isOpen => !isOpen, ct);
    
    public async Task UpdatePage(Page? selectedPage, CancellationToken ct)
    {
        _logger.LogInformation($"UpdatePage fired with {selectedPage?.Name}");
        if (selectedPage is null)
            return;
        await SetPage(selectedPage, ct);
    }

    public async ValueTask ButtonPressed(AacButton button, CancellationToken ct)
    {
        foreach (var effect in _actionDispatcher.CreatePlan(button))
        {
            switch (effect)
            {
                case AppendTextEffect append:
                    await Message.UpdateAsync(
                        current => current + append.Text +
                                   (append.AddSpace ? " " : string.Empty), ct);
                    break;

                case NavigatePageEffect navigate:
                    var page = await _pageService.GetById(ct, navigate.PageId);
                    if (page is null)
                        throw new InvalidOperationException("The target page was not found.");

                    await SetPage(page, ct);
                    break;
            }
        }
    }
    public async Task LoadNextPage(CancellationToken ct)
    {
        _logger.LogDebug("Loading next page");
        if (_forwardPage.Count == 0)
            return;

        var currentPage = _lastPage ?? await Page;
        var page = _forwardPage.Pop();
        if (currentPage is not null)
            _backPage.Push(currentPage);
        _lastPage = page;
        await Page.UpdateAsync(_ => page, ct);
        var placements = await LoadButtons(page, ct);
        await Buttons.UpdateAsync(_ => placements, ct);
    }
    public async Task LoadPreviousPage(CancellationToken ct)
    {
        _logger.LogDebug("Loading previous page");
        if (_backPage.Count == 0)
            return;

        var currentPage = _lastPage ?? await Page;
        var page = _backPage.Pop();
        if (currentPage is not null)
            _forwardPage.Push(currentPage);
        _lastPage = page;
        await Page.UpdateAsync(_ => page, ct);
        var placements = await LoadButtons(page, ct);
        await Buttons.UpdateAsync(_ => placements, ct);
    }

    private async Task SetPage(Page page, CancellationToken ct)
    {
        var currentPage = _lastPage ?? await Page;
        if (currentPage?.Id == page.Id)
        {
            _lastPage = page;
            return;
        }

        if (currentPage is not null)
            _backPage.Push(currentPage);

        _forwardPage.Clear();
        _lastPage = page;
        await Page.UpdateAsync(_ => page, ct);
        var placements = await LoadButtons(page, ct);
        await Buttons.UpdateAsync(_ => placements, ct);
    }

    private async Task<ImmutableList<ButtonPlacement>> LoadButtons(Page? page, CancellationToken ct)
    {
        if (page is null)
            return ImmutableList<ButtonPlacement>.Empty;

        var stopwatch = Stopwatch.StartNew();
        var placements = await _buttonService.GetAllFromPage(ct, page.Id);
        var immutablePlacements = placements.ToImmutableList();
        stopwatch.Stop();
        _logger.LogInformation(
            $"Loaded {immutablePlacements.Count} button placements in {stopwatch.ElapsedMilliseconds}ms");
        return immutablePlacements;
    }
    
    public async ValueTask SetHomePage(Page? selectedPage, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation($"SetHomePage fired with {selectedPage?.Name}");
            var profile = await _profile.LoadAsync(ct);
            _logger.LogInformation($"Loaded profile with Home Page id {profile?.HomePageId}");
            if (profile is null || selectedPage is null)
                return;
            profile.HomePageId = selectedPage.Id;
            _logger.LogInformation($"Set Home Page id to {selectedPage.Id}");
            await _profile.SaveAsync(profile, ct);
            var tempProfile = await _profile.LoadAsync(ct);
            _logger.LogInformation(
                $"Id expected: {selectedPage.Id}\n actual id: {tempProfile?.HomePageId}");
            await HomePage.UpdateAsync(_ => selectedPage, ct);
            _messenger.Send(new SettingsChangedMessage(profile));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error setting home page: {ex.Message}");
        }
    }
    public async Task SetDrawerLocation(DrawerLocationOptions? selectedLocation, CancellationToken ct)
    {
        _logger.LogInformation($"SetDrawerLocation invoked with {selectedLocation?.Direction}");
        if (selectedLocation is null)
            return;

        var direction = selectedLocation.Direction;
        var json = new JsonStore<Profile>("profile.json");
        var profile = await json.LoadAsync(ct);
        if (profile is null)
            return;
        profile.DrawerOpenDirection = (int)direction;
        await json.SaveAsync(profile, ct);
        _messenger.Send(new SettingsChangedMessage(profile));
        _logger.LogInformation($"SetDrawerLocation finished with {direction}");
    }

    private void OnProfileSettingsChanged(Profile profile) =>
        _ = RefreshProfileStatesAsync(profile);

    private async Task RefreshProfileStatesAsync(Profile profile)
    {
        try
        {
            var direction = profile.DrawerOpenDirection is int value &&
                            Enum.IsDefined(typeof(DrawerOpenDirection), value)
                ? (DrawerOpenDirection)value
                : DrawerOpenDirection.Right;

            await SelectedDrawerLocation.UpdateAsync(_ => direction, CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to refresh profile settings");
        }
    }

    public async Task OpenSetting(CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("Opening Setting");
            if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
            {
                _logger.LogInformation($"Opening Setting on {Environment.OSVersion.Platform} in a new windows");
                await SettingMessage.UpdateAsync(_ => "", CancellationToken.None);
                await _settingsWindowService.OpenAsync();
                _logger.LogInformation($"Settings opened");
            }
            else
            {
                await _navigator.NavigateRouteAsync(this, "Setting", cancellation: ct);
                _logger.LogInformation($"Settings opened");
            }
        } catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open settings");
        }
    }
    public async Task CloseSetting(CancellationToken ct)
    {
        _logger.LogInformation("Closing Setting");
        if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
        {
            _logger.LogInformation("Closing Setting on Windows, Linux or MacOS");
            await _settingsWindowService.CloseAsync();
            _logger.LogInformation("Setting closed");
        }
        else
        {
            _logger.LogInformation("Closing Setting on other platforms");
            await _navigator.NavigateBackAsync(this, cancellation: ct);
            _logger.LogInformation("Setting closed");
        }
    }

    public async Task Backup(CancellationToken ct)
    {
        var picker = new FolderPicker();
        picker.SuggestedStartLocation = PickerLocationId.Desktop;
        picker.FileTypeFilter.Add("*");
        var dir = await picker.PickSingleFolderAsync();
        if (dir is null || string.IsNullOrWhiteSpace(dir.Path))
            return;

        var choice = await _backupProtectionDialogService.ShowAsync(ct);
        if (choice is null)
            return;
        
        await IsNotBackup.UpdateAsync(_ => false, CancellationToken.None);
        await BackupStatus.UpdateAsync(_ => "Creating backup...", CancellationToken.None);
        try
        {
            string archivePath = string.Empty;
            if (choice.Encrypt) 
                archivePath = await _localBackupService.CreateBackup(dir.Path, true, choice.Password, ct);
            else
                archivePath = await _localBackupService.CreateBackup(dir.Path, false, string.Empty, ct);

            await BackupStatus.UpdateAsync(_ => "Validating Backup...", CancellationToken.None);
            if (LocalBackupService.IsPasswordProtected(archivePath))
            {
                await _localBackupService.ValidateBackup(archivePath, true, choice.Password, ct);
            }
            else
            {
                await _localBackupService.ValidateBackup(archivePath, false, string.Empty, ct);
            }
            
            await BackupStatus.UpdateAsync(_ => "Backup created successfully.", CancellationToken.None);
            await Task.Delay(1000, ct);
            await BackupStatus.UpdateAsync(_ => string.Empty, CancellationToken.None);
            await IsNotBackup.UpdateAsync(_ => true, CancellationToken.None);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            await BackupStatus.UpdateAsync(_ => "Backup canceled.", CancellationToken.None);
            await IsNotBackup.UpdateAsync(_ => true, CancellationToken.None);
            throw;
        }
        catch (InvalidDataException ex)
        {
            _logger.LogError(ex, "Failed to create backup");
            await BackupStatus.UpdateAsync(_ => $"Backup failed: {ex.Message}", CancellationToken.None);
            await IsNotBackup.UpdateAsync(_ => true, CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create backup");
            await BackupStatus.UpdateAsync(_ => $"Backup failed: {ex.Message}", CancellationToken.None);
            await IsNotBackup.UpdateAsync(_ => true, CancellationToken.None);
            throw;
        }
    }
    
    public async Task RestoreBackup(CancellationToken ct)
    {
        var picker = new FileOpenPicker();
        picker.SuggestedStartLocation = PickerLocationId.Desktop;
        picker.FileTypeFilter.Add(".connectionbackup");
        var archive = await picker.PickSingleFileAsync();
        if (archive == null)
            return;

        try
        {
            var password = string.Empty;
            if (LocalBackupService.IsPasswordProtected(archive.Path))
            {
                var enteredPassword = await _passwordDialogService.ShowAsync(ct);
                if (enteredPassword is null)
                    return;

                password = enteredPassword;
            }
            
            await IsNotBackup.UpdateAsync(_ => false, CancellationToken.None);
            await BackupStatus.UpdateAsync(_ => "Validating Backup...", CancellationToken.None);
            if (LocalBackupService.IsPasswordProtected(archive.Path))
            {
                await _localBackupService.ValidateBackup(archive.Path, true, password, ct);
            }
            else
            {
                await _localBackupService.ValidateBackup(archive.Path, false, password, ct);
            }
            await BackupStatus.UpdateAsync(_ => "Restoring backup...", CancellationToken.None);
            await _localBackupService.RestoreBackup(archive.Path, password, ct);
            await BackupStatus.UpdateAsync(_ => "Backup restored successfully. Restart the app to apply changes", CancellationToken.None);
            await IsNotBackup.UpdateAsync(_ => true, CancellationToken.None);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            await BackupStatus.UpdateAsync(_ => "Restore canceled.", CancellationToken.None);
            await IsNotBackup.UpdateAsync(_ => true, CancellationToken.None);
            throw;
        }
        catch (InvalidDataException ex)
        {
            _logger.LogError(ex, "Failed to create backup");
            await BackupStatus.UpdateAsync(_ => $"Restore have failed. Reason: {ex.Message}", CancellationToken.None);
            await IsNotBackup.UpdateAsync(_ => true, CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to restore backup");
            await BackupStatus.UpdateAsync(_ => $"Restore have failed. Reason: {ex.Message}", CancellationToken.None);
            await IsNotBackup.UpdateAsync(_ => true, CancellationToken.None);
            throw;
        }
    }

    public Task SaveAccent(Color color, CancellationToken ct) =>
        StoreAccent($"#{color.R:X2}{color.G:X2}{color.B:X2}", ct);
    
    public Task ResetAccent(string hex, CancellationToken ct) =>
        StoreAccent(hex, ct);

    private async Task StoreAccent(string? hex, CancellationToken ct)
    {
        var profile = await _profile.LoadAsync(ct);
        if (profile is null)
            return;
        
        profile.AccentColor = hex;
        await _profile.SaveAsync(profile, ct);
        AccentThemes.Apply(hex);
    }
    public async ValueTask SetFont(FontChoice? choice, CancellationToken ct)
    {
        if (choice is null)
            return;
        var profile = await _profile.LoadAsync(ct);
        if (profile is null)
            return;
        var currentFontId = FontThemes.FontOptions
            .FirstOrDefault(font => string.Equals(font.Id, profile.FontFamilyId, StringComparison.Ordinal))?.Id
            ?? FontThemes.FontOptions[0].Id;
        if (string.Equals(currentFontId, choice.Id, StringComparison.Ordinal))
            return;

        profile.FontFamilyId = choice?.Id;
        await _profile.SaveAsync(profile, ct);
        FontThemes.ApplyScale(profile.FontScalePercent ?? 100, profile.FontFamilyId);
        await SettingMessage.UpdateAsync(_ => $"Font have been changed. Please restart the app to apply!", CancellationToken.None);
        _messenger.Send(new SettingsChangedMessage(profile));
    }
    
    public async Task OpenAbout(CancellationToken ct)
    {
        _logger.LogInformation("Opening about page");
        await _navigator.NavigateRouteAsync(this, "About", cancellation: ct);
    }
    
    public async Task CloseAbout(CancellationToken ct)
    {
        await _navigator.NavigateBackAsync(ct);
    }

    public async Task ResetFactorySetting(CancellationToken ct)
    {
        _logger.LogDebug("Resetting factory settings");
        try
        {
            if (!await _confirmationDialogService.ShowAsync(ct))
                return;
            _logger.LogDebug("User confirmed reset");
            var profile = await _profile.LoadAsync(ct);
            if (profile is null)
            {
                await SettingMessage.UpdateAsync(
                    _ => "Factory settings could not be reset because the profile could not be loaded.",
                    CancellationToken.None);
                return;
            }

            FactoryResetDefaults.Apply(profile);
            await _profile.SaveAsync(profile, ct);
            AccentThemes.Apply(profile.AccentColor);
            FontThemes.ApplyScale(profile.FontScalePercent ?? 100, profile.FontFamilyId);
            await SettingMessage.UpdateAsync(
                _ => "Factory settings have been reset. Please restart the app to apply!",
                CancellationToken.None);
            _messenger.Send(new SettingsChangedMessage(profile));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            await SettingMessage.UpdateAsync(_ => "Factory reset was canceled.", CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reset factory settings");
            await SettingMessage.UpdateAsync(
                _ => "Factory settings could not be reset. Please try again.",
                CancellationToken.None);
        }
    }
}
