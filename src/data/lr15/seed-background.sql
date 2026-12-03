-- LR15, task 4. Demo data for background tasks. Yehor Sadkovyi.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;

IF DB_NAME() NOT IN (N'CineVaultDb_LR15', N'CineVaultDb_LR15_Check')
    THROW 51015, 'Use an isolated LR15 database.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Movies WHERE Title = N'LR15 - Active')
BEGIN
    BEGIN TRANSACTION;
    DECLARE @Now datetime2 = SYSUTCDATETIME();
    DECLARE @Today date = CONVERT(date, @Now);

    INSERT dbo.Movies (Title, Description, ReleaseDate, Genre, Director, IsDeleted)
    VALUES (N'LR15 - Active', N'Active reviews and comments.', DATEADD(day,-30,@Today), N'Drama', N'Mira Vale', 0),
           (N'LR15 - Old no reviews', N'Released over three years ago.', DATEADD(year,-4,@Today), N'Drama', N'Mira Vale', 0),
           (N'LR15 - Old review', N'Latest review over two years old.', DATEADD(month,-31,@Today), N'Drama', N'Mira Vale', 0),
           (N'LR15 - Recent review', N'Old film with a recent review.', DATEADD(year,-4,@Today), N'Drama', N'Mira Vale', 0),
           (N'LR15 - Recent no reviews', N'Recently released film.', DATEADD(month,-6,@Today), N'Drama', N'Mira Vale', 0);

    INSERT dbo.Users (Username, Email, Password, CreatedAt, IsDeleted)
    VALUES (N'lr15-viewer-a', N'lr15-a@example.test', N'LR15-Demo-Only!', DATEADD(year,-4,@Now), 0),
           (N'lr15-viewer-b', N'lr15-b@example.test', N'LR15-Demo-Only!', DATEADD(year,-4,@Now), 0);

    DECLARE @UserA int = (SELECT Id FROM dbo.Users WHERE Email = N'lr15-a@example.test' AND IsDeleted = 0);
    DECLARE @UserB int = (SELECT Id FROM dbo.Users WHERE Email = N'lr15-b@example.test' AND IsDeleted = 0);

    INSERT dbo.Reviews (MovieId, UserId, Rating, Comment, CreatedAt, IsDeleted)
    SELECT Id, @UserA, 8, N'Test review A.', DATEADD(day,-10,@Now), 0 FROM dbo.Movies WHERE Title = N'LR15 - Active'
    UNION ALL SELECT Id, @UserB, 6, N'Test review B.', DATEADD(day,-5,@Now), 0 FROM dbo.Movies WHERE Title = N'LR15 - Active'
    UNION ALL SELECT Id, @UserA, 4, N'Old test review.', DATEADD(month,-30,@Now), 0 FROM dbo.Movies WHERE Title = N'LR15 - Old review'
    UNION ALL SELECT Id, @UserA, 9, N'Recent test review.', DATEADD(day,-14,@Now), 0 FROM dbo.Movies WHERE Title = N'LR15 - Recent review';

    INSERT dbo.Comments (ReviewId, UserId, Text, Rating, CreatedAt, IsDeleted)
    SELECT r.Id, @UserB, N'Test comment.', 9, DATEADD(day,-4,@Now), 0
    FROM dbo.Reviews AS r JOIN dbo.Movies AS m ON m.Id = r.MovieId
    WHERE m.Title = N'LR15 - Active' AND r.UserId = @UserA;
    COMMIT TRANSACTION;
END;

SELECT m.Id, m.Title, m.ReleaseDate, m.IsDeleted, MAX(r.CreatedAt) AS LastReview
FROM dbo.Movies AS m
LEFT JOIN dbo.Reviews AS r ON r.MovieId = m.Id AND r.IsDeleted = 0
WHERE m.Title LIKE N'LR15 - %'
GROUP BY m.Id, m.Title, m.ReleaseDate, m.IsDeleted
ORDER BY m.Id;

SELECT m.Id AS MovieId, r.Id AS ReviewId, r.UserId, r.Rating
FROM dbo.Reviews AS r JOIN dbo.Movies AS m ON m.Id = r.MovieId
WHERE m.Title = N'LR15 - Active'
ORDER BY r.Id;
