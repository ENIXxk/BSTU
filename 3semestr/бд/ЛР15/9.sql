USE UNIVER
GO

CREATE TRIGGER DDL_UNIVER ON DATABASE
FOR DDL_DATABASE_LEVEL_EVENTS AS
declare @t varchar(50) =  EVENTDATA().value('(/EVENT_INSTANCE/EventType)[1]', 'varchar(50)');
declare @t1 varchar(50) = EVENTDATA().value('(/EVENT_INSTANCE/ObjectName)[1]', 'varchar(50)');
declare @t2 varchar(50) = EVENTDATA().value('(/EVENT_INSTANCE/ObjectType)[1]', 'varchar(50)'); 
print 'Тип события: '+ @t;
print 'Имя объекта: '+ @t1;
print 'Тип объекта: '+ @t2;
raiserror( N'операции с БД UNIVER запрещены', 16, 1);  
rollback;    

GO

CREATE TABLE NEW_TABLE
(NUM INT)

