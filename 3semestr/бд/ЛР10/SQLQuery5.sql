use tempdb;
create table #buftable
(
    numk int, 
    justnum int identity(1, 1),
    sstring varchar(100)
);

set nocount on;           
declare @i int = 0;

while @i < 10000      
begin
    insert #buftable(numk, sstring) 
    values (floor(30000 * rand()), concat('строка ', @i));
    set @i = @i + 1; 
end;

create nonclustered index ix_numk on #buftable(numk);

select 
    name as [индекс], 
    avg_fragmentation_in_percent as [фрагментация (%)]
from 
    sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
    object_id(N'#buftable'), null, null, null) ss  
join 
    sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id  
where 
    name is not null;

declare @j int = 0;
while @j < 5000
begin
    update #buftable
    set numk = numk + 1000
    where justnum = @j;
    set @j = @j + 1;
end;

select 
    name as [индекс(после обновления)], 
    avg_fragmentation_in_percent as [фрагментация (%)]
from 
    sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
    object_id(N'#buftable'), null, null, null) ss  
join 
    sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id  
where 
    name is not null;

alter index ix_numk on #buftable reorganize;

select 
    name as [индекс(после реорганизации)], 
    avg_fragmentation_in_percent as [фрагментация (%)]
from 
    sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
    object_id(N'#buftable'), null, null, null) ss  
join 
    sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id  
where 
    name is not null;

alter index ix_numk on #buftable rebuild with (online = off);
select 
    name as [индекс(после перестройки)], 
    avg_fragmentation_in_percent as [фрагментация (%)]
from 
    sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
    object_id(N'#buftable'), null, null, null) ss  
join 
    sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id  
where 
    name is not null;

drop table #buftable;