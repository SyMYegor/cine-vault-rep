-- LR15, task 4. Verify saved statistics and soft deletions. Yehor Sadkovyi.
SET NOCOUNT ON;

SELECT DB_NAME() AS DatabaseName;
SELECT name, physical_name FROM sys.database_files;

SELECT m.Id, m.Title, m.IsDeleted, m.DeletedAt,
       s.AverageRating, s.ReviewsCount, s.CommentsCount,
       s.IsDeleted AS StatisticIsDeleted, s.LastUpdated
FROM dbo.Movies AS m
LEFT JOIN dbo.MovieStatistics AS s ON s.MovieId = m.Id
WHERE m.Title LIKE N'LR15 - %'
ORDER BY m.Id;
