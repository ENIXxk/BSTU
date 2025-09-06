USE UNIVER; 
GO
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; 
BEGIN TRANSACTION; 
PRINT 'Первое чтение (до изменений)';
SELECT auditorium_capacity FROM AUDITORIUM WHERE auditorium_name = '1';
UPDATE AUDITORIUM 
SET auditorium_capacity = auditorium_capacity + 5  
WHERE auditorium_name = '1';  

PRINT 'Второе чтение (после изменений)';
SELECT auditorium_capacity FROM AUDITORIUM WHERE auditorium_name = '1'; 

COMMIT TRANSACTION; 
SELECT * FROM AUDITORIUM WHERE auditorium_name = '1'; 
GO