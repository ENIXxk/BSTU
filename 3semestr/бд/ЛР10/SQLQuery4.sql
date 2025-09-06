use univer;
set nocount on;           
create table #tempfourth (
    num int,
    name nvarchar(20)
);
declare @x int = 1;
while @x < 1000
begin
    insert into #tempfourth values (floor(3000 * rand()), concat('строка', @x));
    set @x += 1;
end;
select *
from #tempfourth 
where num < 1000;
create nonclustered index idx_filtered on #tempfourth (num) 
where num < 1000;
select num
from #tempfourth 
where num < 1000;
