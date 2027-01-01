using Microsoft.EntityFrameworkCore;
using ProjectConnection.Storage.Context;
using System.Diagnostics;

namespace ProjectConnection;

internal static class DatabaseBootstrapper
{
    private static readonly string[] QueryFiles =
    [
        "GetAllButtons.sql",
        "GetAllPages.sql",
        "GetActionFromButtonId.sql",
        "GetButtonIdFromButtonPlacement.sql"
    ];

    private static readonly string[] ConfigFiles =
    [
        "profile.json"
    ];

    private static readonly string[] PhotoFiles =
    [
        "Coding_Mug_on_a_Modern_Desk.png",
        "Cozy_Sleeping_Tabby_Cat.png",
        "homeworkdirartifactsnature_resized.png"
    ];

    public static async Task InitializeAsync()
    {
#if __WASM__
        var applicationDataFolder = await Windows.Storage.ApplicationData.Current.LocalFolder.CreateFolderAsync(
            "ProjectConnection",
            Windows.Storage.CreationCollisionOption.OpenIfExists);
        ProjectConnectionFilePaths.SetRootDirectory(applicationDataFolder.Path);
#endif

        RunTimed("Create database directory", () => Directory.CreateDirectory(Path.GetDirectoryName(ProjectConnectionFilePaths.DatabasePath)!));
        RunTimed("Create query directory", () => Directory.CreateDirectory(ProjectConnectionFilePaths.QueryDirectory));
        RunTimed("Create photo directory", () => Directory.CreateDirectory(ProjectConnectionFilePaths.PhotoDirectory));

        foreach (var configFile in ConfigFiles)
        {
            await RunTimedAsync(
                $"Copy packaged config {configFile}",
                () => CopyPackagedFileIfMissingAsync(
                    $"Configs/{configFile}",
                    Path.Combine(ProjectConnectionFilePaths.ConfigsDirectory, configFile)));
        }

        foreach (var queryFile in QueryFiles)
        {
            await RunTimedAsync(
                $"Copy packaged query {queryFile}",
                () => CopyPackagedFileAsync(
                    $"Query/{queryFile}",
                    ProjectConnectionFilePaths.GetQueryPath(queryFile)));
        }

        foreach (var photoFile in PhotoFiles)
        {
            await RunTimedAsync($"Copy packaged photo {photoFile}", () => CopyPackagedPhotoIfMissingAsync(photoFile));
        }

        if (!File.Exists(ProjectConnectionFilePaths.DatabasePath))
        {
            await RunTimedAsync(
                "Copy packaged database",
                () => CopyPackagedFileAsync("Data/Disability.db", ProjectConnectionFilePaths.DatabasePath));
        }
        else
        {
            Console.WriteLine("[Bootstrap] Packaged database copy skipped; database already exists.");
        }

        await using var db = RunTimed("Create database context", () => new AACDBContext());
        await RunTimedAsync("Apply database migrations", () => db.Database.MigrateAsync());
    }

    private static T RunTimed<T>(string operation, Func<T> action)
    {
        var stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"[Bootstrap] {operation} started.");

        try
        {
            var result = action();
            Console.WriteLine($"[Bootstrap] {operation} completed in {stopwatch.ElapsedMilliseconds} ms.");
            return result;
        }
        catch (Exception exception)
        {
            Console.WriteLine($"[Bootstrap] {operation} failed after {stopwatch.ElapsedMilliseconds} ms: {exception}");
            throw;
        }
    }

    private static async Task RunTimedAsync(string operation, Func<Task> action)
    {
        var stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"[Bootstrap] {operation} started.");

        try
        {
            await action();
            Console.WriteLine($"[Bootstrap] {operation} completed in {stopwatch.ElapsedMilliseconds} ms.");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"[Bootstrap] {operation} failed after {stopwatch.ElapsedMilliseconds} ms: {exception}");
            throw;
        }
    }

    private static async Task CopyPackagedPhotoIfMissingAsync(string fileName)
    {
        var destinationPath = ProjectConnectionFilePaths.GetPhotoPath(fileName);
        if (File.Exists(destinationPath))
            return;

        var sourceFile = await Windows.Storage.StorageFile.GetFileFromApplicationUriAsync(
            new Uri($"ms-appx:///Photos/{fileName}"));
        await using var source = await sourceFile.OpenStreamForReadAsync();
        await using var destination = File.Create(destinationPath);
        await source.CopyToAsync(destination);
    }

    private static async Task CopyPackagedFileAsync(string packagePath, string destinationPath)
    {
#if ANDROID
        var context = Android.App.Application.Context
            ?? throw new InvalidOperationException("The Android application context is unavailable.");
        var assets = context.Assets
            ?? throw new InvalidOperationException("The Android package assets are unavailable.");
        await using var source = assets.Open(packagePath);
#elif __WASM__
        var sourceFile = await Windows.Storage.StorageFile.GetFileFromApplicationUriAsync(
            new Uri($"ms-appx:///{packagePath}"));
        await using var source = await sourceFile.OpenStreamForReadAsync();
#else
        var sourcePath = Path.Combine(
            AppContext.BaseDirectory,
            packagePath.Replace('/', Path.DirectorySeparatorChar));
        await using var source = File.OpenRead(sourcePath);
#endif
        await using var destination = File.Create(destinationPath);
        await source.CopyToAsync(destination);
    }

    private static async Task CopyPackagedFileIfMissingAsync(string packagePath, string destinationPath)
    {
        if (File.Exists(destinationPath))
            return;

        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
        await CopyPackagedFileAsync(packagePath, destinationPath);
    }
}