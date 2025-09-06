use UNIVER;
go
create view [Лекционные аудитории]
as select a.AUDITORIUM, a.AUDITORIUM_NAME from AUDITORIUM a
where a.AUDITORIUM_TYPE like 'ЛК'
go 
select * from [Лекционные аудитории]
