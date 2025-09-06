use UNIVER;

exec sp_helpindex 'AUDITORIUM'
exec sp_helpindex 'AUDITORIUM_TYPE'
exec sp_helpindex 'FACULTY'
exec sp_helpindex 'GROUPS'
exec sp_helpindex 'PROFESSION'
exec sp_helpindex 'PROGRESS'
exec sp_helpindex 'PULPIT'
exec sp_helpindex 'STUDENT'
exec sp_helpindex 'SUBJECT'
exec sp_helpindex 'TEACHER'

drop table if exists #Temp;
create table #Temp(
num int,
name nvarchar(20)
)
declare @x int = 0;
while @x < 1000
begin
set @x = @x + 1;
insert into #Temp values(floor(3000 * RAND()), CONCAT('Строка', @x))
end;
create clustered index #TempInd on #Temp(num asc);
select * from #Temp t where t.num < 200;
