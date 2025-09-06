USE UNIVER;
DECLARE local_cursor CURSOR LOCAL FOR
SELECT AUDITORIUM_TYPENAME FROM AUDITORIUM_TYPE;
DECLARE global_cursor CURSOR GLOBAL FOR
SELECT FACULTY_NAME FROM FACULTY;
OPEN local_cursor;
PRINT 'Локальный курсор:';
DECLARE @local_auditorium VARCHAR(30);
FETCH NEXT FROM local_cursor INTO @local_auditorium;
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT @local_auditorium;
    FETCH NEXT FROM local_cursor INTO @local_auditorium;
END;
CLOSE local_cursor;
DEALLOCATE local_cursor;

GO 

DECLARE @local_auditorium VARCHAR(30);
BEGIN TRY
    FETCH NEXT FROM local_cursor INTO @local_auditorium; 
    PRINT '2. ' + @local_auditorium;
END TRY
BEGIN CATCH
    PRINT 'Ошибка: ' + ERROR_MESSAGE();
END CATCH;

GO  
OPEN global_cursor;
PRINT 'Глобальный курсор:';
DECLARE @global_faculty VARCHAR(50);
FETCH NEXT FROM global_cursor INTO @global_faculty;
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT @global_faculty;
    FETCH NEXT FROM global_cursor INTO @global_faculty;
END;
CLOSE global_cursor;
DEALLOCATE global_cursor;
GO