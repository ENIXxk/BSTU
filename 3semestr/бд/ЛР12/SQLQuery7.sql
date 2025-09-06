use UNIVER;
delete from auditorium 
where auditorium_name = '2';
--go
--set transaction isolation level serializable; 
--begin transaction; 
--print 'первое чтение';  
--select * from auditorium where auditorium_capacity >= 90;  
--update auditorium 
--set auditorium_capacity = auditorium_capacity + 5 
--where auditorium_capacity > 100; 
--insert into auditorium (auditorium, auditorium_name, auditorium_type, auditorium_capacity) 
--values ('123-4', '2', 'лк', 90); 

--commit transaction; 
--print 'второе чтение';  
--select * from auditorium where auditorium_capacity > 100; 
--select * from auditorium; 
--go

go
begin transaction; 
update AUDITORIUM 
set auditorium_capacity = auditorium_capacity + 5 
where auditorium_capacity > 90;
insert into AUDITORIUM (auditorium, auditorium_name, auditorium_type, auditorium_capacity) 
values ('123-4', '2', 'ЛК', 90); 
-- t1
commit transaction; 
select * from AUDITORIUM;  
-- t2
go