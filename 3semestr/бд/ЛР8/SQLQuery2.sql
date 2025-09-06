use UNIVER;
go
Create view [Количество кафедр]
as select f.FACULTY as [Факультет], count(p.PULPIT) [Количество кафедр]
from FACULTY f inner join PULPIT p on f.FACULTY = p.FACULTY
GROUP BY f.FACULTY
go 
select * from [Количество кафедр]
