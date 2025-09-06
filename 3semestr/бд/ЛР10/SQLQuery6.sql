use tempdb;
CREATE table #temptable
(    numK int, 
      justNum int identity(1, 1),
      Sstring varchar(100)
);

  set nocount on;           
  declare @i int = 0;
  while   @i < 10000      
  begin
       INSERT #temptable(numK, Sstring) values(floor(30000*RAND()), concat('строка ', @i));
        set @i = @i + 1; 
  end;
INSERT top(50) PERCENT INTO #temptable(numK, Sstring) select numK, Sstring from #temptable;

drop index if exists idx_num on #temptable;
create index idx_num on #temptable (numK)
with (fillfactor = 65);

select name [Индекс], avg_fragmentation_in_percent [Фрагментация (%)]
from sys.dm_db_index_physical_stats(DB_ID(N'TEMPDB'), 
OBJECT_ID(N'#EX'), null, null, null) res  
JOIN sys.indexes res1 ON res.object_id = res1.object_id AND res.index_id = res1.index_id  
where name IS NOT NULL;
drop table #temptable;
