declare @x numeric(10, 5) = 1.00000;
while @x = @x
begin	
set @x*=1.5;
if (@x < 256) print 'Число x меньше 256 и равно: ' + cast(@x as varchar(9))
else
return;
end;
