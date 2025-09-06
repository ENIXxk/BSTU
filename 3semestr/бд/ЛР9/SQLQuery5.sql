use univer;
declare @x int = (select count(*) from GROUPS g); 
if (select count(*) from GROUPS g) > 20
begin 
print 'Количество групп больше 20. ';
print 'Количество групп: ' + cast(@x as varchar)
end;
else 
begin 
print 'Количество групп меньше 20.';
print 'Количество групп: ' + cast(@x as varchar)
end;

