IF OBJECT_ID(N'dbo.ApiConfiguration', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApiConfiguration
    (
        Id        int IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_ApiConfiguration PRIMARY KEY,
        Name      varchar(100) NOT NULL,
        ApiUrl    varchar(1000) NOT NULL,
        ApiKey    varchar(1000) NULL,
        IsActive  bit NOT NULL
            CONSTRAINT DF_ApiConfiguration_IsActive DEFAULT (1),
        CreatedAt datetime2 NOT NULL
            CONSTRAINT DF_ApiConfiguration_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt datetime2 NULL,
        CONSTRAINT UQ_ApiConfiguration_Name UNIQUE (Name)
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.Usp_GetApiConfiguration
(
    @Keyword varchar(100)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        Id,
        Name,
        ApiUrl,
        ApiKey
    FROM dbo.ApiConfiguration
    WHERE IsActive = 1
      AND Name = @Keyword;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.ApiConfiguration
    WHERE Name = 'AutoJobDescription'
)
BEGIN
    INSERT INTO dbo.ApiConfiguration (Name, ApiUrl, ApiKey)
    VALUES
    (
        'AutoJobDescription',
        'https://auto-job-description-api.onrender.com/api/v1/job-descriptions/generate',
        NULL
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.ApiConfiguration
    WHERE Name = 'ResumeParser'
)
BEGIN
    INSERT INTO dbo.ApiConfiguration (Name, ApiUrl, ApiKey)
    VALUES
    (
        'ResumeParser',
        'https://resume-parser-api-qg5s.onrender.com/api/v1/resumes/parse',
        NULL
    );
END;
GO
