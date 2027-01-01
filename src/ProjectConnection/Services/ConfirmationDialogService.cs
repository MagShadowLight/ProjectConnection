using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ProjectConnection.Helpers;
using ProjectConnection.Presentation;

namespace ProjectConnection.Services;

public interface IConfirmationDialogService
{
    Task<bool> ShowAsync(CancellationToken ct);
}

public sealed class ConfirmationDialogService : IConfirmationDialogService
{
    private readonly DispatchHelpers _dispatchHelpers;
    private XamlRoot? _xamlRoot;

    public ConfirmationDialogService(DispatchHelpers dispatchHelpers)
    {
        _dispatchHelpers = dispatchHelpers;
    }

    public void SetXamlRoot(XamlRoot xamlRoot) => _xamlRoot = xamlRoot;

    public Task<bool> ShowAsync(CancellationToken ct) =>
        _dispatchHelpers.RunOnMainThreadAsync(async () =>
        {
            ct.ThrowIfCancellationRequested();

            var xamlRoot = _xamlRoot ?? throw new InvalidOperationException(
                "The confirmation dialog cannot be shown until the settings page has loaded.");

            var dialog = new ConfirmationDialog { XamlRoot = xamlRoot };
            var result = await dialog.ShowAsync();

            ct.ThrowIfCancellationRequested();

            return result == ContentDialogResult.Primary;
        });
}