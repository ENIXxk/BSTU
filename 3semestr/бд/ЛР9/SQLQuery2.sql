use univer;
declare @countAud int = (select sum(a.AUDITORIUM_CAPACITY) from AUDITORIUM a); 
if @countAud > 200
begin 
declare @amountAud int = (select count(a.AUDITORIUM) from AUDITORIUM a);
declare @mediumCap float = @countAud / @amountAud;
declare @underMidCap int = (select count(a.AUDITORIUM) from AUDITORIUM a where a.AUDITORIUM_CAPACITY < @mediumCap);
declare @percentage float = (@underMidCap * 100.0) / @amountAud;
print 'Вместимость больше 200: ' + cast(@countAud as varchar);
print 'Количество аудиторий: ' + cast(@amountAud as varchar);
print 'Средняя вместимость аудиторий: ' + cast(@mediumCap as varchar);
print 'Количество аудиторий, вместимость которых меньше средней: ' + cast(@underMidCap as varchar);
print 'Процент аудиторий, вместимость которых меньше средней: ' + cast(@percentage as varchar);
end
else if @countAud  <= 200 print 'Размер общей вместимости ' + cast(@countAud as varchar);
