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

    private static readonly string[] PhotoFiles =
    [
        "Coding_Mug_on_a_Modern_Desk.png",
        "Cozy_Sleeping_Tabby_Cat.png",
        "homeworkdirartifactsnature_resized.png"
    ];

    public static async Task InitializeAsync()
    {
        RunTimed("Create database directory", () => Directory.CreateDirectory(Path.GetDirectoryName(ProjectConnectionFilePaths.DatabasePath)!));
        RunTimed("Create query directory", () => Directory.CreateDirectory(ProjectConnectionFilePaths.QueryDirectory));
        RunTimed("Create photo directory", () => Directory.CreateDirectory(ProjectConnectionFilePaths.PhotoDirectory));
        await RunTimedAsync("Copy packaged configs", () => CopyPackagedDirectoryIfMissingAsync("Configs", ProjectConnectionFilePaths.ConfigsDirectory));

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
#else
        var sourcePath = Path.Combine(
            AppContext.BaseDirectory,
            packagePath.Replace('/', Path.DirectorySeparatorChar));
        await using var source = File.OpenRead(sourcePath);
#endif
        await using var destination = File.Create(destinationPath);
        await source.CopyToAsync(destination);
    }

    private static async Task CopyPackagedDirectoryIfMissingAsync(string packagePath, string destinationPath)
    {
        Directory.CreateDirectory(destinationPath);

#if ANDROID
        var context = Android.App.Application.Context
            ?? throw new InvalidOperationException("The Android application context is unavailable.");
        var assets = context.Assets
            ?? throw new InvalidOperationException("The Android package assets are unavailable.");
        await CopyPackagedAndroidDirectoryIfMissingAsync(assets, packagePath, destinationPath);
#else
        var sourceDirectory = Path.Combine(
            AppContext.BaseDirectory,
            packagePath.Replace('/', Path.DirectorySeparatorChar));

        foreach (var sourcePath in Directory.EnumerateFiles(sourceDirectory, "*", SearchOption.AllDirectories))
        {
            var relativePath = Path.GetRelativePath(sourceDirectory, sourcePath);
            var packagedFilePath = Path.Combine(packagePath, relativePath).Replace(Path.DirectorySeparatorChar, '/');
            var localFilePath = Path.Combine(destinationPath, relativePath);
            await CopyPackagedFileIfMissingAsync(packagedFilePath, localFilePath);
        }
#endif
    }

#if ANDROID
    private static async Task CopyPackagedAndroidDirectoryIfMissingAsync(
        Android.Content.Res.AssetManager assets,
        string packagePath,
        string destinationPath)
    {
        foreach (var entry in assets.List(packagePath) ?? [])
        {
            var packagedEntryPath = $"{packagePath}/{entry}";
            var localEntryPath = Path.Combine(destinationPath, entry);
            var nestedEntries = assets.List(packagedEntryPath) ?? [];

            if (nestedEntries.Length > 0)
            {
                Directory.CreateDirectory(localEntryPath);
                await CopyPackagedAndroidDirectoryIfMissingAsync(assets, packagedEntryPath, localEntryPath);
            }
            else
            {
                await CopyPackagedFileIfMissingAsync(packagedEntryPath, localEntryPath);
            }
        }
    }
#endif

    private static async Task CopyPackagedFileIfMissingAsync(string packagePath, string destinationPath)
    {
        if (File.Exists(destinationPath))
            return;

        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
        await CopyPackagedFileAsync(packagePath, destinationPath);
    }
}