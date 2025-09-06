use UNIVER;
declare @forC char(20), @list char(300) = '';
declare CursISiT cursor for select s.SUBJECT from SUBJECT s where s.PULPIT like ('%ИСиТ%');
open CursISiT;
fetch CursISiT into @forC;
print 'Дисциплины ИСиТ';
while @@FETCH_STATUS = 0
begin 
set @list = RTRIM(@forC) + ', ' + @list 
fetch CursISiT into @ForC;
end;
print @list;
close CursISiT;	