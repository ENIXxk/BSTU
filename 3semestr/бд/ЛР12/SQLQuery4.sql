USE UNIVER; 
go
begin transaction;  

update auditorium
set auditorium_capacity = auditorium_capacity - 5  
where auditorium_name = '1'; 
select * from auditorium  
where auditorium_name = '1';

rollback;  

select * from auditorium  
where auditorium_name = '1';
