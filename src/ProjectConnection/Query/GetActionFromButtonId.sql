SELECT
    a.Id,
    a.ButtonId,
    a.ActionType,
    a."Order" AS "Order",
    a.Text,
    a.AddSpace,
    a.TargetPageId
FROM ButtonActions AS a
WHERE a.ButtonId IN @ButtonIds
ORDER BY a.ButtonId, a."Order";
