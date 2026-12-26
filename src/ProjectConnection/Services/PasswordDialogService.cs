using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ProjectConnection.Helpers;
using ProjectConnection.Presentation;

namespace ProjectConnection.Services;

public sealed class PasswordDialogService
{
    private readonly DispatchHelpers _dispatchHelpers;
    private XamlRoot? _xamlRoot;

    public PasswordDialogService(DispatchHelpers dispatchHelpers)
    {
        _dispatchHelpers = dispatchHelpers;
    }

    public void SetXamlRoot(XamlRoot xamlRoot) => _xamlRoot = xamlRoot;

    public Task<string?> ShowAsync(CancellationToken ct) =>
        _dispatchHelpers.RunOnMainThreadAsync(async () =>
        {
            ct.ThrowIfCancellationRequested();

            var xamlRoot = _xamlRoot ?? throw new InvalidOperationException(
                "The password dialog cannot be shown until the settings page has loaded.");

            var dialog = new PasswordDialog { XamlRoot = xamlRoot };
            var result = await dialog.ShowAsync();

            ct.ThrowIfCancellationRequested();

            return result == ContentDialogResult.Primary ? dialog.Password : null;
        });
}