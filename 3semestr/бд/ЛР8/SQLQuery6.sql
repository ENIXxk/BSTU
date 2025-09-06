use UNIVER;
go
alter view [Количество кафедр] with schemabinding
as select f.FACULTY [Факультет], count(p.PULPIT) [Количество к.]
from dbo.FACULTY f inner join dbo.PULPIT p on f.FACULTY = p.FACULTY
group by f.FACULTY
go 
select * from [Количество кафедр]
