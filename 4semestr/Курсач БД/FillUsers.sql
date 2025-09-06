USE TransportApp;
--DECLARE @i int = 1;
--WHILE @i <= 100000
--BEGIN
--INSERT INTO auth.Users(UserRoleID, UserSurname, UserName, UserMiddleName, UserGender, UserEmail, UserPhoneNumber, UserLastLogin, UserPassword)
--VALUES(3, N'Фамилия', N'Имя', N'Отчество', 'M', N'user' + CONVERT(NVARCHAR(10), @i) + N'@test.com', N'+7-999-999-' + CONVERT(NVARCHAR(10), @i),
--GETDATE(),
--N'password123'); SET @i = @i + 1; END;
---- Без индекса
SET STATISTICS TIME ON;
SET STATISTICS IO ON;
SELECT * FROM auth.Users WHERE UserPhoneNumber = '+7-999-999-50000';

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;

--DROP INDEX IX_Users_UserPhoneNumber on auth.Users;
-- с индексом
--SET STATISTICS TIME ON;
--SET STATISTICS IO ON;

--CREATE NONCLUSTERED INDEX IX_Users_UserPhoneNumber ON auth.Users(UserPhoneNumber);
--SELECT * FROM auth.Users WHERE UserPhoneNumber = '+7-999-999-50000';

--SET STATISTICS TIME OFF;
--SET STATISTICS IO OFF;
