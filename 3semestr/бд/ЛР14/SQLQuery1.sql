use UNIVER;
go
--drop function COUNT_STUDENTS;

create function COUNT_STUDENTS(@faculty varchar(20)) returns int
as begin declare @counter int = 0;
set @counter = (select count(IDSTUDENT)
from STUDENT s inner join GROUPS g on g.IDGROUP = s.IDGROUP where g.FACULTY = @faculty);
return @counter;
end;

go
alter function COUNT_STUDENTS(@faculty varchar(20) = NULL, @prof varchar(20) = NULL) returns int
as begin declare @counter int = 0;
set @counter = (select count(IDSTUDENT) from STUDENT s inner join GROUPS g 
on g.IDGROUP = s.IDGROUP inner join PROFESSION p on p.PROFESSION = g.PROFESSION where g.FACULTY = @faculty and p.PROFESSION_NAME = @prof);
return @counter;
end;
go
declare @return int = dbo.COUNT_STUDENTS('ИТ', 'Издательское дело');
print('Количество студентов: ' + cast(@return as varchar(4)));
