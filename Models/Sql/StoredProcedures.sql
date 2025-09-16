-- SQL Server stored procedures for TranslationRecords

IF OBJECT_ID('dbo.usp_SaveTranslationRecord', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_SaveTranslationRecord;
GO
CREATE PROCEDURE dbo.usp_SaveTranslationRecord
    @OriginalText NVARCHAR(MAX),
    @TranslatedText NVARCHAR(MAX),
    @Translator NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO TranslationRecords (OriginalText, TranslatedText, Translator, Timestamp)
    VALUES (@OriginalText, @TranslatedText, @Translator, SYSUTCDATETIME());
END
GO

IF OBJECT_ID('dbo.usp_GetTranslationRecords', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_GetTranslationRecords;
GO
CREATE PROCEDURE dbo.usp_GetTranslationRecords
    @Search NVARCHAR(4000) = NULL,
    @Translator NVARCHAR(100) = NULL,
    @FromDate DATETIME2 = NULL,
    @ToDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, OriginalText, TranslatedText, Translator, Timestamp
    FROM TranslationRecords
    WHERE (@Search IS NULL OR OriginalText LIKE N'%' + @Search + N'%' OR TranslatedText LIKE N'%' + @Search + N'%')
      AND (@Translator IS NULL OR Translator = @Translator)
      AND (@FromDate IS NULL OR Timestamp >= @FromDate)
      AND (@ToDate IS NULL OR Timestamp <= @ToDate)
    ORDER BY Timestamp DESC;
END
GO

