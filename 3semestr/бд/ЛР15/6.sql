USE UNIVER 
GO
CREATE TRIGGER TR_TEACHER_DEL1 ON TEACHER AFTER DELETE
AS DECLARE @DEL VARCHAR(20)
PRINT 'DELETE1'
SELECT @DEL = TEACHER FROM deleted
INSERT INTO TR_AUDIT(STMT, TRNAME, CC) 
VALUES ('DEL', 'TR_TEACHER_DEL1', @DEL)
RETURN
GO
CREATE TRIGGER TR_TEACHER_DEL2 ON TEACHER AFTER DELETE
AS DECLARE @DEL VARCHAR(20)
PRINT 'DELETE2'
SELECT @DEL = TEACHER FROM deleted
INSERT INTO TR_AUDIT(STMT, TRNAME, CC) 
VALUES ('DEL', 'TR_TEACHER_DEL2', @DEL)
RETURN
GO
CREATE TRIGGER TR_TEACHER_DEL3 ON TEACHER AFTER DELETE
AS DECLARE @DEL VARCHAR(20)
PRINT 'DELETE3'
SELECT @DEL = TEACHER FROM deleted
INSERT INTO TR_AUDIT(STMT, TRNAME, CC) 
VALUES ('DEL', 'TR_TEACHER_DEL3', @DEL)
RETURN
GO

exec  SP_SETTRIGGERORDER @triggername = 'TR_TEACHER_DEL3', 
	                        @order = 'First', @stmttype = 'DELETE';

exec  SP_SETTRIGGERORDER @triggername = 'TR_TEACHER_DEL2', 
	                        @order = 'Last', @stmttype = 'DELETE';

select t.name, e.type_desc 
         from sys.triggers  t join  sys.trigger_events e  
                  on t.object_id = e.object_id  
                            where OBJECT_NAME(t.parent_id) = 'TEACHER' and e.type_desc = 'DELETE' ;  																		
INSERT INTO TEACHER VALUES ('Код3', 'Полное имя1', 'м', 'ОХ')
DELETE TEACHER WHERE TEACHER = 'Код1'