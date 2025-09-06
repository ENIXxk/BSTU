use UNIVER;
go
create view Аудитории(AUDITORIUM, AUDITORIUM_TYPE, AUDITORIUM_CAPACITY, AUDITORIUM_NAME)
as select a.AUDITORIUM, a.AUDITORIUM_CAPACITY, a.AUDITORIUM_TYPE, a.AUDITORIUM_NAME from AUDITORIUM a
where a.AUDITORIUM_TYPE in ('ЛК') with check option
go
insert Аудитории values('411-4', 100, 'ЛК', '1')	
select * from Аудитории

