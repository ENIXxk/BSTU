use univer;
--go
--set transaction isolation level repeatable read; 
--begin transaction;  
--print 'первое чтение';  
--select auditorium_capacity from auditorium where auditorium_name = '1'; 
--update auditorium 
--set auditorium_capacity = auditorium_capacity + 5  
--where auditorium_name = '1'; 
--print 'второе чтение';  
--select auditorium_capacity from auditorium where auditorium_name = '1'; 
--commit transaction; 
--select * from auditorium where auditorium_name = '1';
--go
go
begin transaction;  
--1
update auditorium
set auditorium_capacity = auditorium_capacity + 5  
where auditorium_name = '1'; 
commit transaction;
--2
select * from auditorium  
where auditorium_name = '1';