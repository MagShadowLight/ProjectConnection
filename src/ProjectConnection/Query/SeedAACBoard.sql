-- Run once per database. Copy the printed Home PageId into profile.json to select this board at startup.
PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS temp.AACBoardButtons;
DROP TABLE IF EXISTS temp.AACBoardEntityIds;
DROP TABLE IF EXISTS temp.AACBoardGeometryIds;
DROP TABLE IF EXISTS temp.AACBoardPageIds;
DROP TABLE IF EXISTS temp.AACBoardAppearanceId;

BEGIN IMMEDIATE;

CREATE TEMP TABLE AACBoardPageIds
(
    PageIndex INTEGER PRIMARY KEY,
    Id TEXT NOT NULL UNIQUE,
    Name TEXT NOT NULL
);

WITH PageDefinitions (PageIndex, Name) AS
(
    VALUES
        (0, 'Home'),
        (1, 'People'),
        (2, 'Actions'),
        (3, 'Food & Drink'),
        (4, 'Feelings')
)
INSERT INTO AACBoardPageIds (PageIndex, Id, Name)
SELECT
    PageIndex,
    lower(hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-4' ||
          substr(hex(randomblob(2)), 2, 3) || '-' ||
          substr('89ab', (random() & 3) + 1, 1) ||
          substr(hex(randomblob(2)), 2, 3) || '-' || hex(randomblob(6))),
    Name
FROM PageDefinitions;

CREATE TEMP TABLE AACBoardAppearanceId
(
    Id TEXT NOT NULL UNIQUE
);

INSERT INTO AACBoardAppearanceId (Id)
VALUES
(
    lower(hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-4' ||
          substr(hex(randomblob(2)), 2, 3) || '-' ||
          substr('89ab', (random() & 3) + 1, 1) ||
          substr(hex(randomblob(2)), 2, 3) || '-' || hex(randomblob(6)))
);

INSERT INTO Pages (Id, Name, ProfileId)
SELECT Id, Name, NULL
FROM AACBoardPageIds;

INSERT INTO ButtonAppearances
    (Id, BackgroundColor, ForegroundColor, BorderColor, BorderThickness, CornerRadius, FontSize)
SELECT Id, '#F2F6FC', '#15233B', '#52709B', 2, 8, 18
FROM AACBoardAppearanceId;

CREATE TEMP TABLE AACBoardButtons
(
    PageIndex INTEGER NOT NULL,
    Slot INTEGER NOT NULL,
    Label TEXT NOT NULL,
    SpokenText TEXT,
    TargetPageIndex INTEGER,
    PRIMARY KEY (PageIndex, Slot)
);

INSERT INTO AACBoardButtons (PageIndex, Slot, Label, SpokenText, TargetPageIndex)
VALUES
    (0, 0, 'I', 'I', NULL),
    (0, 1, 'want', 'want', NULL),
    (0, 2, 'need', 'need', NULL),
    (0, 3, 'like', 'like', NULL),
    (0, 4, 'don''t like', 'don''t like', NULL),
    (0, 5, 'help', 'help', NULL),
    (0, 6, 'more', 'more', NULL),
    (0, 7, 'all done', 'all done', NULL),
    (0, 8, 'yes', 'yes', NULL),
    (0, 9, 'no', 'no', NULL),
    (0, 10, 'please', 'please', NULL),
    (0, 11, 'thank you', 'thank you', NULL),
    (1, 0, 'Mom', 'Mom', NULL),
    (1, 1, 'Dad', 'Dad', NULL),
    (1, 2, 'Family', 'Family', NULL),
    (1, 3, 'Friend', 'Friend', NULL),
    (1, 4, 'Teacher', 'Teacher', NULL),
    (1, 5, 'Doctor', 'Doctor', NULL),
    (1, 6, 'Nurse', 'Nurse', NULL),
    (1, 7, 'You', 'you', NULL),
    (1, 8, 'Me', 'me', NULL),
    (1, 9, 'My turn', 'my turn', NULL),
    (1, 10, 'Your turn', 'your turn', NULL),
    (1, 11, 'Come here', 'come here', NULL),
    (2, 0, 'Go', 'go', NULL),
    (2, 1, 'Stop', 'stop', NULL),
    (2, 2, 'Eat', 'eat', NULL),
    (2, 3, 'Drink', 'drink', NULL),
    (2, 4, 'Play', 'play', NULL),
    (2, 5, 'Read', 'read', NULL),
    (2, 6, 'Watch', 'watch', NULL),
    (2, 7, 'Listen', 'listen', NULL),
    (2, 8, 'Open', 'open', NULL),
    (2, 9, 'Close', 'close', NULL),
    (2, 10, 'Help', 'help', NULL),
    (2, 11, 'Wait', 'wait', NULL),
    (3, 0, 'Water', 'water', NULL),
    (3, 1, 'Milk', 'milk', NULL),
    (3, 2, 'Juice', 'juice', NULL),
    (3, 3, 'Hungry', 'I am hungry', NULL),
    (3, 4, 'Thirsty', 'I am thirsty', NULL),
    (3, 5, 'Apple', 'apple', NULL),
    (3, 6, 'Banana', 'banana', NULL),
    (3, 7, 'Sandwich', 'sandwich', NULL),
    (3, 8, 'Pizza', 'pizza', NULL),
    (3, 9, 'Snack', 'snack', NULL),
    (3, 10, 'More', 'more', NULL),
    (3, 11, 'Finished', 'I am finished', NULL),
    (4, 0, 'Happy', 'I feel happy', NULL),
    (4, 1, 'Sad', 'I feel sad', NULL),
    (4, 2, 'Angry', 'I feel angry', NULL),
    (4, 3, 'Tired', 'I feel tired', NULL),
    (4, 4, 'Scared', 'I feel scared', NULL),
    (4, 5, 'Sick', 'I feel sick', NULL),
    (4, 6, 'Okay', 'I feel okay', NULL),
    (4, 7, 'Excited', 'I feel excited', NULL),
    (4, 8, 'Worried', 'I feel worried', NULL),
    (4, 9, 'Calm', 'I feel calm', NULL),
    (4, 10, 'Uncomfortable', 'I feel uncomfortable', NULL),
    (4, 11, 'I love you', 'I love you', NULL);

INSERT INTO AACBoardButtons (PageIndex, Slot, Label, SpokenText, TargetPageIndex)
SELECT
    CurrentPage.PageIndex,
    12 + TargetPage.PageIndex -
        CASE WHEN TargetPage.PageIndex > CurrentPage.PageIndex THEN 1 ELSE 0 END,
    TargetPage.Name,
    NULL,
    TargetPage.PageIndex
FROM AACBoardPageIds AS CurrentPage
JOIN AACBoardPageIds AS TargetPage
    ON TargetPage.PageIndex <> CurrentPage.PageIndex;

CREATE TEMP TABLE AACBoardEntityIds
(
    PageIndex INTEGER NOT NULL,
    Slot INTEGER NOT NULL,
    ButtonId TEXT NOT NULL UNIQUE,
    PlacementId TEXT NOT NULL UNIQUE,
    ActionId TEXT NOT NULL UNIQUE,
    PRIMARY KEY (PageIndex, Slot)
);

INSERT INTO AACBoardEntityIds (PageIndex, Slot, ButtonId, PlacementId, ActionId)
SELECT
    PageIndex,
    Slot,
    lower(hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-4' || substr(hex(randomblob(2)), 2, 3) || '-' || substr('89ab', (random() & 3) + 1, 1) || substr(hex(randomblob(2)), 2, 3) || '-' || hex(randomblob(6))),
    lower(hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-4' || substr(hex(randomblob(2)), 2, 3) || '-' || substr('89ab', (random() & 3) + 1, 1) || substr(hex(randomblob(2)), 2, 3) || '-' || hex(randomblob(6))),
    lower(hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-4' || substr(hex(randomblob(2)), 2, 3) || '-' || substr('89ab', (random() & 3) + 1, 1) || substr(hex(randomblob(2)), 2, 3) || '-' || hex(randomblob(6)))
FROM AACBoardButtons;

CREATE TEMP TABLE AACBoardGeometryIds
(
    Slot INTEGER PRIMARY KEY,
    Id TEXT NOT NULL UNIQUE
);

WITH RECURSIVE Slots (Slot) AS
(
    VALUES (0)
    UNION ALL
    SELECT Slot + 1 FROM Slots WHERE Slot < 15
)
INSERT INTO AACBoardGeometryIds (Slot, Id)
SELECT
    Slot,
    lower(hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-4' ||
          substr(hex(randomblob(2)), 2, 3) || '-' ||
          substr('89ab', (random() & 3) + 1, 1) ||
          substr(hex(randomblob(2)), 2, 3) || '-' || hex(randomblob(6)))
FROM Slots;

INSERT INTO ButtonGeometries (Id, "Left", "Top", Width, Height)
SELECT Id, 16 + (Slot % 4) * 132, 16 + (Slot / 4) * 84, 120, 72
FROM AACBoardGeometryIds;

INSERT INTO Buttons (Id, Label, Text, AppearanceId, HasPhoto, PhotoId, PageId)
SELECT
    Entity.ButtonId,
    BoardButton.Label,
    COALESCE(BoardButton.SpokenText, BoardButton.Label),
    Appearance.Id,
    0,
    NULL,
    Page.Id
FROM AACBoardButtons AS BoardButton
JOIN AACBoardEntityIds AS Entity
    ON Entity.PageIndex = BoardButton.PageIndex
   AND Entity.Slot = BoardButton.Slot
JOIN AACBoardPageIds AS Page
    ON Page.PageIndex = BoardButton.PageIndex
CROSS JOIN AACBoardAppearanceId AS Appearance;

INSERT INTO ButtonPlacements (Id, PageId, ButtonId, GeometryId)
SELECT
    Entity.PlacementId,
    Page.Id,
    Entity.ButtonId,
    Geometry.Id
FROM AACBoardButtons AS BoardButton
JOIN AACBoardEntityIds AS Entity
    ON Entity.PageIndex = BoardButton.PageIndex
   AND Entity.Slot = BoardButton.Slot
JOIN AACBoardPageIds AS Page
    ON Page.PageIndex = BoardButton.PageIndex
JOIN AACBoardGeometryIds AS Geometry
    ON Geometry.Slot = BoardButton.Slot;

INSERT INTO ButtonActions
    (Id, ActionType, ButtonId, "Order", Text, AddSpace, TargetPageId)
SELECT
    Entity.ActionId,
    CASE WHEN BoardButton.TargetPageIndex IS NULL THEN 'insert_text' ELSE 'navigate' END,
    Entity.ButtonId,
    0,
    BoardButton.SpokenText,
    CASE WHEN BoardButton.TargetPageIndex IS NULL THEN 1 ELSE NULL END,
    TargetPage.Id
FROM AACBoardButtons AS BoardButton
JOIN AACBoardEntityIds AS Entity
    ON Entity.PageIndex = BoardButton.PageIndex
   AND Entity.Slot = BoardButton.Slot
LEFT JOIN AACBoardPageIds AS TargetPage
    ON TargetPage.PageIndex = BoardButton.TargetPageIndex;

SELECT
    Page.Name,
    Page.Id AS PageId,
    COUNT(Placement.Id) AS PlacementCount
FROM AACBoardPageIds AS Page
LEFT JOIN ButtonPlacements AS Placement
    ON Placement.PageId = Page.Id
GROUP BY Page.PageIndex, Page.Name, Page.Id
ORDER BY Page.PageIndex;

DROP TABLE AACBoardButtons;
DROP TABLE AACBoardEntityIds;
DROP TABLE AACBoardGeometryIds;
DROP TABLE AACBoardPageIds;
DROP TABLE AACBoardAppearanceId;

COMMIT;