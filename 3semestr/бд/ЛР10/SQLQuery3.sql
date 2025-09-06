create table #temptable (
    num int,
    string nvarchar(30)
);
set nocount on;           

declare @x int = 1;
while @x <= 10000
begin
    insert into #temptable values (floor(3000 * rand()), concat('строка', @x));
    set @x += 1;
end;
select *
from #temptable 
where num < 1000;
create nonclustered index idnx_covering on #temptable (num) include (string);
select *
from #temptable 
where num < 1000;
