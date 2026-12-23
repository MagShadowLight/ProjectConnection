using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using ProjectConnection.Storage.Context;
using ProjectConnection.Storage.Models;
using Dapper;
using DefaultNamespace;
using Microsoft.Extensions.Logging;
using ProjectConnection.Core.Handlers;
using ProjectConnection.Storage.Actions;

namespace ProjectConnection.Core.Services;

public class ButtonService(IDbContextFactory<AACDBContext> factory, ILogger<ButtonService> logger) : IService<ButtonPlacement>
{
    static ButtonService()
    {
        SqlMapper.AddTypeHandler(new GuidTypeHandler());
    }

    public async Task<List<ButtonPlacement>> GetAll(CancellationToken ct)
    {
        try {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            await using var db = await factory.CreateDbContextAsync(ct);
            var sql = File.ReadAllText(ProjectConnectionFilePaths.GetQueryPath("GetAllButtons.sql"));
            var command = new CommandDefinition(sql, parameters: new { id = (Guid?)null }, cancellationToken: ct);
            var placements = (await db.Database.GetDbConnection().QueryAsync<Button, ButtonAppearance, Photo, ButtonPlacement, ButtonGeometry, ButtonPlacement>(
                command,
                (button, appearance, photo, placement, geometry) =>
                {
                    button.Appearance = appearance;
                    button.Photo = ResolvePhoto(photo);
                    placement.Button = button;
                    placement.Geometry = geometry;
                    return placement;
                },
                splitOn: "AppearanceSplitId,PhotoSplitId,PlacementSplitId,GeometrySplitId")).AsList();
            await LoadActionsAsync(db, placements, ct);
            sw.Stop();
            var button = placements.FirstOrDefault()?.Button;
            if (button is not null)
            {
                logger.LogInformation($"Button Retrieved: {button.Id}.\n Label: {button.Label}\n BackgroundColor: {button.Appearance?.BackgroundColor}\n" +
                                      $"Foreground {button.Appearance?.ForegroundColor}\n Border Color: {button.Appearance?.BorderColor}\n" +
                                      $"Border Thickness: {button.Appearance?.BorderThickness}\n Corner Radius: {button.Appearance?.CornerRadius}\n" +
                                      $"Font Size: {button.Appearance?.FontSize}");
            }
            logger.LogInformation($"Time taken: {sw.ElapsedMilliseconds} ms");
            return placements;
        } catch (Exception ex) {
            logger.LogError(ex.Message);
            return new List<ButtonPlacement>();
        }
    }
    public async Task<List<ButtonPlacement>> GetAllFromPage(CancellationToken ct, Guid pageId)
    {
        try {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            await using var db = await factory.CreateDbContextAsync(ct);
            var connection = db.Database.GetDbConnection();
            var sql = File.ReadAllText(ProjectConnectionFilePaths.GetQueryPath("GetAllButtons.sql"));
            var command = new CommandDefinition(sql, parameters: new { id = pageId.ToString("D") }, cancellationToken: ct);
            var placements = (await connection.QueryAsync<Button, ButtonAppearance, Photo, ButtonPlacement, ButtonGeometry, ButtonPlacement>(
                command,
                (button, appearance, photo, placement, geometry) =>
                {
                    button.Appearance = appearance;
                    button.Photo = ResolvePhoto(photo);
                    placement.Button = button;
                    placement.Geometry = geometry;
                    return placement;
                },
                splitOn: "AppearanceSplitId,PhotoSplitId,PlacementSplitId,GeometrySplitId")).AsList();
            await LoadActionsAsync(db, placements, ct);
            sw.Stop();
            var button = placements.FirstOrDefault()?.Button;
            if (button is not null)
            {
                logger.LogInformation($"Button Retrieved: {button.Id}.\n Label: {button.Label}\n BackgroundColor: {button.Appearance?.BackgroundColor}\n" +
                                      $"Foreground {button.Appearance?.ForegroundColor}\n Border Color: {button.Appearance?.BorderColor}\n" +
                                      $"Border Thickness: {button.Appearance?.BorderThickness}\n Corner Radius: {button.Appearance?.CornerRadius}\n" +
                                      $"Font Size: {button.Appearance?.FontSize}");
            }
            logger.LogInformation($"Time taken: {sw.ElapsedMilliseconds} ms");
            return placements;
        } catch (Exception ex) {
            logger.LogError(ex.Message);
            return new List<ButtonPlacement>();
        }
    }

    private static Photo? ResolvePhoto(Photo? photo)
    {
        if (photo is null)
            return null;

        var fileName = Path.GetFileName(photo.FilePath);
        photo.FilePath = new Uri(ProjectConnectionFilePaths.GetPhotoPath(fileName)).AbsoluteUri;
        return photo;
    }

    private static async Task LoadActionsAsync(
        AACDBContext db,
        List<ButtonPlacement> placements,
        CancellationToken ct)
    {
        var buttonIds = placements
            .Select(placement => placement.ButtonId)
            .Distinct()
            .Select(buttonId => buttonId.ToString("D"))
            .ToArray();

        var actionsByButtonId = new Dictionary<Guid, List<ButtonActionRow>>();
        if (buttonIds.Length > 0)
        {
            var query = File.ReadAllText(ProjectConnectionFilePaths.GetQueryPath("GetActionFromButtonId.sql"));
            var rows = await db.Database.GetDbConnection().QueryAsync<ButtonActionRow>(
                new CommandDefinition(
                    query,
                    parameters: new { ButtonIds = buttonIds },
                    cancellationToken: ct));

            actionsByButtonId = rows
                .GroupBy(row => row.ButtonId)
                .ToDictionary(group => group.Key, group => group.ToList());
        }

        foreach (var placement in placements)
        {
            var button = placement.Button;
            var actions = actionsByButtonId.TryGetValue(placement.ButtonId, out var actionRows)
                ? actionRows.Select(MapAction).ToList()
                : new List<ButtonAction>();

            foreach (var action in actions)
            {
                action.Button = button;
            }

            button.Actions = actions;
        }
    }

    private static ButtonAction MapAction(ButtonActionRow row) => row.ActionType switch
    {
        "insert_text" or nameof(InsertTextAction) => new InsertTextAction
        {
            Id = row.Id,
            ButtonId = row.ButtonId,
            Order = row.Order,
            Text = row.Text ?? string.Empty,
            AddSpace = row.AddSpace ?? true
        },
        "navigate" or nameof(NavigateAction) => new NavigateAction
        {
            Id = row.Id,
            ButtonId = row.ButtonId,
            Order = row.Order,
            TargetPageId = row.TargetPageId ?? throw new InvalidOperationException(
                $"Navigate action {row.Id} has no TargetPageId.")
        },
        _ => throw new NotSupportedException(
            $"Unknown button action type '{row.ActionType}'.")
    };

    private sealed class ButtonActionRow
    {
        public Guid Id { get; set; }
        public Guid ButtonId { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public int Order { get; set; }
        public string? Text { get; set; }
        public bool? AddSpace { get; set; }
        public Guid? TargetPageId { get; set; }
    }

    public async Task<ButtonPlacement> GetById(CancellationToken ct, Guid id)
    {
        try {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            await using var db = await factory.CreateDbContextAsync(ct);
            var button = await db.ButtonPlacements
                .Where(b => b.Id == id)
                .FirstOrDefaultAsync(ct);
            sw.Stop();
            logger.LogInformation($"Time taken: {sw.ElapsedMilliseconds} ms");
            return button;
        } catch (Exception ex) {
            logger.LogError(ex.Message);
            return new ButtonPlacement();
        }
    }
}
