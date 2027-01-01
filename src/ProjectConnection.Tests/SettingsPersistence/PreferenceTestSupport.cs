using System.Globalization;
using System.Reflection;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ProjectConnection.Backup.Services;
using ProjectConnection.Models;
using ProjectConnection.Presentation;
using ProjectConnection.Services;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;
using ProjectConnection.Storage.Persistence;
using Uno.Extensions.Localization;

namespace ProjectConnection.Tests;

internal sealed class TemporaryPreferenceAppData : IDisposable
{
    private readonly string _path = Path.Combine(
        Path.GetTempPath(), $"ProjectConnectionPreferenceTests-{Guid.NewGuid():N}");
    private readonly string? _originalXdgDataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
    private readonly string? _originalLocalAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA");

    public TemporaryPreferenceAppData()
    {
        Directory.CreateDirectory(_path);
        Environment.SetEnvironmentVariable(
            OperatingSystem.IsWindows() ? "LOCALAPPDATA" : "XDG_DATA_HOME", _path);

        var expectedRoot = Path.GetFullPath(_path) + Path.DirectorySeparatorChar;
        var actualRoot = Path.GetFullPath(ProjectConnectionFilePaths.RootDirectory);
        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        if (actualRoot.StartsWith(expectedRoot, comparison))
            return;

        RestoreEnvironment();
        Directory.Delete(_path, recursive: true);
        NUnit.Framework.Assert.Ignore("The platform did not redirect LocalApplicationData to the temporary test directory.");
    }

    public void Dispose()
    {
        RestoreEnvironment();
        if (Directory.Exists(_path))
            Directory.Delete(_path, recursive: true);
    }

    private void RestoreEnvironment()
    {
        Environment.SetEnvironmentVariable("XDG_DATA_HOME", _originalXdgDataHome);
        Environment.SetEnvironmentVariable("LOCALAPPDATA", _originalLocalAppData);
    }
}

internal static class PreferenceTestFactory
{
    public static MainModel CreateMainModel(
        ILocalizationService localizationService,
        bool confirmFactoryReset = false,
        Exception? confirmationException = null) => new(
        new TestStringLocalizer(),
        Microsoft.Extensions.Options.Options.Create(new AppConfig { Environment = "Test" }),
        null!,
        null!,
        null!,
        null!,
        NullLogger<MainModel>.Instance,
        null!,
        null!,
        WeakReferenceMessenger.Default,
        new LocalBackupService(),
        null!,
        null!,
        new TestConfirmationDialogService(confirmFactoryReset, confirmationException),
        null!,
        localizationService);

    public static ILocalizationService CreateLocalizationService(
        IEnumerable<CultureInfo> supportedCultures,
        CultureInfo currentCulture,
        out TestLocalizationServiceProxy proxy)
    {
        var service = DispatchProxy.Create<ILocalizationService, TestLocalizationServiceProxy>();
        proxy = (TestLocalizationServiceProxy)(object)service;
        proxy.SupportedCultures = supportedCultures.ToArray();
        proxy.CurrentCulture = currentCulture;
        return service;
    }
}

internal sealed class TestConfirmationDialogService(bool shouldConfirm, Exception? exceptionToThrow = null)
    : IConfirmationDialogService
{
    public Task<bool> ShowAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (exceptionToThrow is not null)
            throw exceptionToThrow;
        return Task.FromResult(shouldConfirm);
    }
}

public class TestLocalizationServiceProxy : DispatchProxy
{
    public CultureInfo[] SupportedCultures { get; set; } = [];
    public CultureInfo CurrentCulture { get; set; } = CultureInfo.GetCultureInfo("en");
    public CultureInfo? AppliedCulture { get; private set; }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        return targetMethod?.Name switch
        {
            "get_SupportedCultures" => SupportedCultures,
            "get_CurrentCulture" => CurrentCulture,
            "SetCurrentCultureAsync" => SetCulture(targetMethod.ReturnType, args),
            _ => throw new NotSupportedException($"Unexpected localization service member: {targetMethod?.Name}")
        };
    }

    private object? SetCulture(Type returnType, object?[]? args)
    {
        AppliedCulture = (CultureInfo)args![0]!;
        if (returnType == typeof(Task))
            return Task.CompletedTask;
        if (returnType == typeof(ValueTask))
            return ValueTask.CompletedTask;
        throw new NotSupportedException($"Unexpected culture setter return type: {returnType}");
    }
}

internal sealed class TestStringLocalizer : IStringLocalizer
{
    public LocalizedString this[string name] => new(name, name switch
    {
        "ApplicationName" => "ProjectConnection.Tests",
        "LanguageRestartMessage" => "Language saved. Restart the app to apply it.",
        _ => name
    });

    public LocalizedString this[string name, params object[] arguments] =>
        new(name, string.Format(CultureInfo.InvariantCulture, this[name].Value, arguments));

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        Enumerable.Empty<LocalizedString>();
}

internal static class TestProjectPaths
{
    public static string ProjectRoot
    {
        get
        {
            for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            {
                if (File.Exists(Path.Combine(directory.FullName, "ProjectConnection.sln")) &&
                    File.Exists(Path.Combine(directory.FullName, "ProjectConnection", "Presentation", "SettingPage.xaml")))
                    return directory.FullName;
            }

            throw new DirectoryNotFoundException("Could not locate the ProjectConnection source tree from the test output directory.");
        }
    }
}