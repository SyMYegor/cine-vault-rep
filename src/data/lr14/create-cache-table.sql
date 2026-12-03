-- ЛР14, завдання 2. Таблиця розподіленого кешу SQL Server. Єгор Садковий.
IF OBJECT_ID(N'dbo.CacheTable', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CacheTable] (
        [Id] NVARCHAR(449) COLLATE Latin1_General_100_BIN2 NOT NULL PRIMARY KEY,
        [Value] VARBINARY(MAX) NOT NULL,
        [ExpiresAtTime] DATETIMEOFFSET NOT NULL,
        [SlidingExpirationInSeconds] BIGINT NULL,
        [AbsoluteExpiration] DATETIMEOFFSET NULL
    );
    CREATE INDEX IX_CacheTable_ExpiresAtTime ON [dbo].[CacheTable] ([ExpiresAtTime]);
END;
