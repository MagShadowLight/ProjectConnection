using System.Diagnostics;
using System.Runtime.InteropServices;
using Windows.Storage.Pickers;
using Windows.UI;
using CommunityToolkit.Mvvm.Messaging;
using ProjectConnection.Backup.Services;
using ProjectConnection.Core.Actions;
using ProjectConnection.Core.Services;
using ProjectConnection.Helpers;
using ProjectConnection.Messages;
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
        PasswordDialogService passwordDialogService)
    {
        Title = "Main";
        Title += $" - {localizer["ApplicationName"]}";
        Title += $" - {appInfo?.Value?.Environment}";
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
    }
    private Stack<Page> _backPage = new Stack<Page>();
    private Stack<Page> _forwardPage = new Stack<Page>();
    private Page? _lastPage;
    public string? AppVersion { get; }
    public string? Title { get; }
    public IState<bool> IsNotBackup => State.Value(this, () => true);
    
    public IState<String> Message => State.Value(this, () => "");
    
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
    
    public async Task SetHomePage(Page? selectedPage, CancellationToken ct)
    {
        _logger.LogInformation($"SetHomePage fired with {selectedPage?.Name}");
        var json = new JsonStore<Profile>("profile.json");
        var profile = await json.LoadAsync(ct);
        if (profile is null || selectedPage is null)
            return;
        profile.HomePageId = selectedPage.Id;
        await json.SaveAsync(profile, ct);
        _messenger.Send(new SettingsChangedMessage(profile));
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
}
