use UNIVER;
go
create function FSUBJECTS(@p varchar(20)) returns varchar(300)
as begin 
declare @disc varchar(50);
declare @result varchar(500) = 'Перечень дисциплин: ';
declare FDISC cursor local for select SUBJECT_NAME from SUBJECT s inner join PULPIT p on s.PULPIT = p.PULPIT where p.PULPIT = @p;
open FDISC;
fetch FDISC into @disc;
while @@FETCH_STATUS = 0
begin
set @result =	@result + ', ' + rtrim(@disc);
fetch FDISC into @disc;
end;
return @result;
end;
go
select 
    p.PULPIT, 
    dbo.FSUBJECTS(p.PULPIT) AS SUBJECTS
from PULPIT p
where p.PULPIT = 'ИСиТ';