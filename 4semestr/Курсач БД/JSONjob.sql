USE TransportApp;
GO

-- Экспорт в JSON-файл
IF OBJECT_ID('dbo.ExportSuppliersToJson', 'P') IS NOT NULL
    DROP PROCEDURE dbo.ExportSuppliersToJson;
GO

CREATE PROCEDURE dbo.ExportSuppliersToJson
    @FilePath NVARCHAR(4000)
AS
BEGIN
    SET NOCOUNT ON;

    IF OBJECT_ID('tempdb..#tmpSup') IS NOT NULL
        DROP TABLE #tmpSup;

    CREATE TABLE #tmpSup (
        ID_SUP            INT,
        SupCompanyName    NVARCHAR(255),
        SupLegalType      NVARCHAR(50),
        SupTaxNumber      NVARCHAR(20),
        SupLicenseNumber  NVARCHAR(50),
        SupLicenseExp     DATE,
        SupAdress         NVARCHAR(MAX),
        SupFleetSize      INT,
        SupInsuranceInfo  NVARCHAR(MAX),
        SupRating         FLOAT,
        SupJoinedDate     DATE,
        SupDocuments      NVARCHAR(MAX),
        SupContactPhone   NVARCHAR(20),
        SupContactEmail   NVARCHAR(255),
        SupEmergencyPhone NVARCHAR(20)
    );

    INSERT INTO #tmpSup
    SELECT 
        SupID,
        SupCompanyName,
        SupLegalType,
        SupTaxNumber,
        SupLicenseNumber,
        SupLicenseExp,
        SupAdress,
        SupFleetSize,
        SupInsuranceInfo,
        CAST(SupRating AS DECIMAL(5,2)) AS SupRating,
        SupJoinedDate,
        SupDocuments,
        SupContactPhone,
        SupContactEmail,
        SupEmergencyPhone
    FROM suppliers.Suppliers;

    DECLARE @Json NVARCHAR(MAX);
    SET @Json = (
        SELECT 
            ID_SUP,
            SupCompanyName,
            SupLegalType,
            SupTaxNumber,
            SupLicenseNumber,
            SupLicenseExp,
            SupAdress,
            SupFleetSize,
            SupInsuranceInfo,
            CAST(SupRating AS DECIMAL(5,2)) AS SupRating,
            SupJoinedDate,
            SupDocuments,
            SupContactPhone,
            SupContactEmail,
            SupEmergencyPhone
        FROM #tmpSup
        FOR JSON PATH, ROOT('suppliers'), INCLUDE_NULL_VALUES
    );

    DECLARE @SQL NVARCHAR(MAX);
    SET @SQL = N'
        DECLARE @handle INT;
        EXEC sp_OACreate ''Scripting.FileSystemObject'', @handle OUT;
        
        EXEC sp_OAMethod @handle, ''OpenTextFile'', NULL, ''' + @FilePath + ''', 2, 1;
        DECLARE @file INT;
        
        EXEC sp_OAMethod @handle, ''OpenTextFile'', @file OUT, ''' + @FilePath + ''', 8, 1;
        EXEC sp_OAMethod @file, ''WriteLine'', NULL, ''' + REPLACE(@Json, '''', '''''') + ''';
        EXEC sp_OADestroy @file;
        EXEC sp_OADestroy @handle;
    ';

    BEGIN TRY
        EXEC sp_executesql @SQL;
        RAISERROR('Экспорт в JSON-файл %s выполнен успешно.',0,1,@FilePath);
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000);
        SET @ErrorMessage = ERROR_MESSAGE();
        RAISERROR (@ErrorMessage, 16, 1);
    END CATCH;
END;
GO

-- Импорт из JSON-файла
IF OBJECT_ID('dbo.ImportSuppliersFromJson', 'P') IS NOT NULL
    DROP PROCEDURE dbo.ImportSuppliersFromJson;
GO

CREATE PROCEDURE dbo.ImportSuppliersFromJson
    @FilePath NVARCHAR(4000)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Json NVARCHAR(MAX),
            @SQL NVARCHAR(MAX);

    SET @SQL = N'
        SELECT @JsonOut = BulkColumn 
        FROM OPENROWSET(
            BULK ''' + @FilePath + ''', 
            SINGLE_CLOB
        ) AS j;
    ';

    EXEC sp_executesql 
        @SQL,
        N'@JsonOut NVARCHAR(MAX) OUTPUT',
        @JsonOut = @Json OUTPUT;

    IF @Json IS NULL
    BEGIN
        RAISERROR('Не удалось прочитать JSON из файла %s',16,1,@FilePath);
        RETURN;
    END

    IF OBJECT_ID('tempdb..#tmpSup') IS NOT NULL
        DROP TABLE #tmpSup;

    CREATE TABLE #tmpSup (
        ID_SUP            INT,
        SupCompanyName    NVARCHAR(255),
        SupLegalType      NVARCHAR(50),
        SupTaxNumber      NVARCHAR(20),
        SupLicenseNumber  NVARCHAR(50),
        SupLicenseExp     DATE,
        SupAdress         NVARCHAR(MAX),
        SupFleetSize      INT,
        SupInsuranceInfo  NVARCHAR(MAX),
        SupRating         FLOAT,
        SupJoinedDate     DATE,
        SupDocuments      NVARCHAR(MAX),
        SupContactPhone   NVARCHAR(20),
        SupContactEmail   NVARCHAR(255),
        SupEmergencyPhone NVARCHAR(20)
    );

    INSERT INTO #tmpSup
    SELECT
        JSON_VALUE(value, '$.ID_SUP')            AS ID_SUP,
        JSON_VALUE(value, '$.SupCompanyName')    AS SupCompanyName,
        JSON_VALUE(value, '$.SupLegalType')      AS SupLegalType,
        JSON_VALUE(value, '$.SupTaxNumber')      AS SupTaxNumber,
        JSON_VALUE(value, '$.SupLicenseNumber')  AS SupLicenseNumber,
        JSON_VALUE(value, '$.SupLicenseExp')     AS SupLicenseExp,
        JSON_VALUE(value, '$.SupAdress')         AS SupAdress,
        JSON_VALUE(value, '$.SupFleetSize')      AS SupFleetSize,
        JSON_VALUE(value, '$.SupInsuranceInfo')  AS SupInsuranceInfo,
        JSON_VALUE(value, '$.SupRating')         AS SupRating,
        JSON_VALUE(value, '$.SupJoinedDate')     AS SupJoinedDate,
        JSON_VALUE(value, '$.SupDocuments')      AS SupDocuments,
        JSON_VALUE(value, '$.SupContactPhone')   AS SupContactPhone,
        JSON_VALUE(value, '$.SupContactEmail')   AS SupContactEmail,
        JSON_VALUE(value, '$.SupEmergencyPhone') AS SupEmergencyPhone
    FROM OPENJSON(@Json);
	SET IDENTITY_INSERT suppliers.Suppliers ON;
    MERGE suppliers.Suppliers AS target
    USING #tmpSup AS src
      ON target.SupID = src.ID_SUP
    WHEN MATCHED THEN
      UPDATE SET
        SupCompanyName    = src.SupCompanyName,
        SupLegalType      = src.SupLegalType,
        SupTaxNumber      = src.SupTaxNumber,
        SupLicenseNumber  = src.SupLicenseNumber,
        SupLicenseExp     = src.SupLicenseExp,
        SupAdress         = src.SupAdress,
        SupFleetSize      = src.SupFleetSize,
        SupInsuranceInfo  = src.SupInsuranceInfo,
        SupRating         = src.SupRating,
        SupJoinedDate     = src.SupJoinedDate,
        SupDocuments      = src.SupDocuments,
        SupContactPhone   = src.SupContactPhone,
        SupContactEmail   = src.SupContactEmail,
        SupEmergencyPhone = src.SupEmergencyPhone
    WHEN NOT MATCHED THEN
      INSERT (
        SupID, SupUserID, SupCompanyName, SupLegalType, SupTaxNumber,
        SupLicenseNumber, SupLicenseExp, SupAdress, SupFleetSize,
        SupInsuranceInfo, SupRating, SupJoinedDate, SupDocuments,
        SupContactPhone, SupContactEmail, SupEmergencyPhone
      )
      VALUES (
        src.ID_SUP, NULL, src.SupCompanyName, src.SupLegalType, src.SupTaxNumber,
        src.SupLicenseNumber, src.SupLicenseExp, src.SupAdress, src.SupFleetSize,
        src.SupInsuranceInfo, src.SupRating, src.SupJoinedDate, src.SupDocuments,
        src.SupContactPhone, src.SupContactEmail, src.SupEmergencyPhone
      );
	 SET IDENTITY_INSERT suppliers.Suppliers OFF;
    RAISERROR('Импорт из JSON-файла %s выполнен.',0,1,@FilePath);
END;
GO

-- запуск
-- безопасность выключить
EXEC sp_configure 'show advanced options', 1;
RECONFIGURE;
EXEC sp_configure 'ole automation procedures', 1;
RECONFIGURE;
EXEC sp_configure 'xp_cmdshell', 1;
RECONFIGURE;

--беззопасность включить
EXEC sp_configure 'ole automation procedures', 0;
RECONFIGURE;
EXEC sp_configure 'xp_cmdshell', 0;
RECONFIGURE;
EXEC sp_configure 'show advanced options', 0;
RECONFIGURE;

EXEC dbo.ExportSuppliersToJson @FilePath = 'D:\labs\4semestr\Курсач БД\SoftDetails\EXPORTDATA.json';
EXEC dbo.ImportSuppliersFromJson @FilePath = 'D:\labs\4semestr\Курсач БД\SoftDetails\DATA.json';
select * from suppliers.Suppliers;
