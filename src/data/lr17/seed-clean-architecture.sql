-- ЛР17, завдання 7. Дані для Swagger і фонових служб. Єгор Садковий.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;

IF DB_NAME() NOT IN (N'CineVaultDb_LR17', N'CineVaultDb_LR17_Check')
    THROW 51017, 'Use a dedicated LR17 database.', 1;

BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.Movies WHERE Title = N'Inception' AND ReleaseDate = '20100716')
    INSERT dbo.Movies (Title, Description, ReleaseDate, Genre, Director, IsDeleted)
    VALUES (N'Inception', N'Local CineVault LR17 entry.', '20100716', N'Sci-Fi', N'Christopher Nolan', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Movies WHERE Title = N'LR17 old movie')
    INSERT dbo.Movies (Title, Description, ReleaseDate, IsDeleted)
    VALUES (N'LR17 old movie', N'Background cleanup demo without reviews.',
            DATEADD(year, -4, CONVERT(date, SYSUTCDATETIME())), 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'lr17-viewer@example.test')
    INSERT dbo.Users (Username, Email, Password, CreatedAt, IsDeleted)
    VALUES (N'lr17-viewer', N'lr17-viewer@example.test', N'LR17-Only-Demo!', SYSUTCDATETIME(), 0);

DECLARE @movieId int = (SELECT TOP (1) Id FROM dbo.Movies WHERE Title = N'Inception' AND IsDeleted = 0 ORDER BY Id);
DECLARE @userId int = (SELECT TOP (1) Id FROM dbo.Users WHERE Email = N'lr17-viewer@example.test' AND IsDeleted = 0 ORDER BY Id);
IF @movieId IS NULL OR @userId IS NULL
    THROW 51018, 'The LR17 demo movie or user was previously removed.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Reviews WHERE MovieId = @movieId AND UserId = @userId)
    INSERT dbo.Reviews (MovieId, UserId, Rating, Comment, CreatedAt, IsDeleted)
    VALUES (@movieId, @userId, 9, N'Local CineVault LR17 review.', SYSUTCDATETIME(), 0);

COMMIT;

SELECT Id, Title, ReleaseDate, IsDeleted, DeletedAt FROM dbo.Movies
WHERE Title IN (N'Inception', N'LR17 old movie') ORDER BY Id;
