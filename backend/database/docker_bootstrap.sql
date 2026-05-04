/* Arranque idempotente para contenedores (sin DROP de datos). Ejecutar primero en master y luego en NPS_Dev. */
IF DB_ID(N'NPS_Dev') IS NULL
BEGIN
    CREATE DATABASE NPS_Dev;
END
GO

USE NPS_Dev;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL,
        Role TINYINT NOT NULL,
        FailedLoginAttempts INT NOT NULL CONSTRAINT DF_Users_Failed DEFAULT (0),
        IsLocked BIT NOT NULL CONSTRAINT DF_Users_Locked DEFAULT (0),
        CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Users_Created DEFAULT (SYSUTCDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.Votes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Votes (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Votes PRIMARY KEY,
        UserId UNIQUEIDENTIFIER NOT NULL CONSTRAINT FK_Votes_Users FOREIGN KEY REFERENCES dbo.Users(Id),
        Score TINYINT NOT NULL CONSTRAINT CK_Votes_Score CHECK (Score BETWEEN 0 AND 10),
        CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Votes_Created DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_Votes_User UNIQUE (UserId)
    );
END
GO

IF OBJECT_ID(N'dbo.RefreshTokens', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RefreshTokens (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_RefreshTokens PRIMARY KEY,
        UserId UNIQUEIDENTIFIER NOT NULL CONSTRAINT FK_RefreshTokens_Users FOREIGN KEY REFERENCES dbo.Users(Id),
        Token NVARCHAR(500) NOT NULL,
        ExpiresAtUtc DATETIME2 NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_RT_Created DEFAULT (SYSUTCDATETIME()),
        RevokedAtUtc DATETIME2 NULL
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_RefreshTokens_Token' AND object_id = OBJECT_ID(N'dbo.RefreshTokens'))
BEGIN
    CREATE INDEX IX_RefreshTokens_Token ON dbo.RefreshTokens (Token);
END
GO
