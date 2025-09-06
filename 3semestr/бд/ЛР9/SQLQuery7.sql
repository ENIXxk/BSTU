create table #TempT (
    ID int,
    NameN nvarchar(20),
    Score int
);
declare @Counter int = 1;
while @Counter <= 10
begin
    insert into #TempT (ID, NameN, Score)
    values (@Counter, CONCAT('Name ', @Counter), RAND() * 100);
    set @Counter += 1; 
end
select * from #TempT;