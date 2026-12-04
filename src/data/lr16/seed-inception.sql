-- LR16, task 8. Local movie for checking GetById with OMDb. Yehor Sadkovyi.
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
IF DB_NAME() NOT IN (N'CineVaultDb_LR16', N'CineVaultDb_LR16_Check')
    THROW 51016, 'Use an LR16 database.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Movies WHERE Title=N'Inception' AND ReleaseDate='20100716' AND IsDeleted=0)
    INSERT dbo.Movies (Title, Description, ReleaseDate, Genre, Director, IsDeleted)
    VALUES (N'Inception', N'Local CineVault entry.', '20100716', N'Sci-Fi', N'Christopher Nolan', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email=N'lr16-viewer@example.test' AND IsDeleted=0)
    INSERT dbo.Users (Username, Email, Password, CreatedAt, IsDeleted)
    VALUES (N'lr16-viewer', N'lr16-viewer@example.test', N'LR16-Demo-Only!', SYSUTCDATETIME(), 0);

INSERT dbo.Reviews (MovieId, UserId, Rating, Comment, CreatedAt, IsDeleted)
SELECT m.Id, u.Id, 9, N'Local CineVault review.', SYSUTCDATETIME(), 0
FROM dbo.Movies AS m CROSS JOIN dbo.Users AS u
WHERE m.Title=N'Inception' AND m.ReleaseDate='20100716' AND m.IsDeleted=0
  AND u.Email=N'lr16-viewer@example.test' AND u.IsDeleted=0
  AND NOT EXISTS (SELECT 1 FROM dbo.Reviews AS r
      WHERE r.MovieId=m.Id AND r.UserId=u.Id AND r.IsDeleted=0);

SELECT m.Id, m.Title, m.ReleaseDate, m.IsDeleted, COUNT(r.Id) AS LocalReviews
FROM dbo.Movies AS m LEFT JOIN dbo.Reviews AS r ON r.MovieId=m.Id AND r.IsDeleted=0
WHERE m.Title=N'Inception' AND m.IsDeleted=0
GROUP BY m.Id, m.Title, m.ReleaseDate, m.IsDeleted;
