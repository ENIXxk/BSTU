use UNIVER;
set nocount on;           
create table #TempSec(
num int,
string nvarchar(30))
declare @x int = 1;
while @x < 10000
begin
insert into #TempSec values(floor(3000 * RAND()), CONCAT('Строка', @x))
set @x += 1;
end;
create nonclustered index #TempSecInd on #TempSec(num);
select num from #TempSec t where t.num < 1000;

