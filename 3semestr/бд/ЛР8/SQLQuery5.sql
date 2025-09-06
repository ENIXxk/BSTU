use UNIVER;
go
create view Дисциплины 
as select top 100 s.SUBJECT_NAME [Наименование дисциплины], s.SUBJECT [Код дисциплины], s.PULPIT [код кафедры] from SUBJECT s
order by s.SUBJECT_NAME
go
select * from Дисциплины