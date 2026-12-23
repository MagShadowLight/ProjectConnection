SELECT
    b.Id,
    b.Label,
    b.Text,
    b.AppearanceId,
    b.HasPhoto,
    b.PhotoId,
    b.PageId,
    ba.Id AS AppearanceSplitId,
    ba.Id,
    ba.BackgroundColor,
    ba.ForegroundColor,
    ba.BorderColor,
    ba.BorderThickness,
    ba.CornerRadius,
    ba.FontSize,
    photo.Id AS PhotoSplitId,
    photo.Id,
    photo.FilePath,
    bp.Id AS PlacementSplitId,
    bp.Id,
    bp.PageId,
    bp.ButtonId,
    bp.GeometryId,
    bg.Id AS GeometrySplitId,
    bg.Id,
    bg.Left,
    bg.Top,
    bg.Width,
    bg.Height
FROM ButtonPlacements bp
INNER JOIN Buttons b ON b.Id = bp.ButtonId
LEFT JOIN ButtonAppearances ba ON ba.Id = b.AppearanceId
LEFT JOIN PhotoReferences photo ON photo.Id = b.PhotoId
INNER JOIN ButtonGeometries bg ON bg.Id = bp.GeometryId
WHERE @id IS NULL OR bp.PageId = @id;
