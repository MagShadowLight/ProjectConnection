using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ProjectConnection.Helpers;
using ProjectConnection.Presentation;

namespace ProjectConnection.Services;

public sealed class BackupProtectionDialogService
{
    private readonly DispatchHelpers _dispatchHelpers;
    private XamlRoot? _xamlRoot;

    public BackupProtectionDialogService(DispatchHelpers dispatchHelpers)
    {
        _dispatchHelpers = dispatchHelpers;
    }

    public void SetXamlRoot(XamlRoot xamlRoot) => _xamlRoot = xamlRoot;

    public Task<BackupProtectionChoice?> ShowAsync(CancellationToken ct) =>
        _dispatchHelpers.RunOnMainThreadAsync(async () =>
        {
            ct.ThrowIfCancellationRequested();

            var xamlRoot = _xamlRoot ?? throw new InvalidOperationException(
                "The backup dialog cannot be shown until the settings page has loaded.");

            var dialog = new BackupDialog { XamlRoot = xamlRoot };
            var result = await dialog.ShowAsync();

            ct.ThrowIfCancellationRequested();

            return result switch
            {
                ContentDialogResult.Primary =>
                    new BackupProtectionChoice(true, dialog.Password),
                ContentDialogResult.Secondary =>
                    new BackupProtectionChoice(false, null),
                _ => null
            };
        });
}
