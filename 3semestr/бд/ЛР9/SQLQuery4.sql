declare @t float; 
declare @x float; 
declare @Z float; 
set @t = 2.0; 
set @x = 1.0;  
if @t > @x
begin
    set @Z = POWER(SIN(@t), 2);  
end
else if @t < @x
begin
    set @Z = 4 * (@t + @x); 
end
else
begin
    set @Z = 1 - EXP(-POWER(@t, 2)); 
end
select @Z AS ЗначениеZ;

------------------------------------------------------------

select
    s.NAME,
    CONCAT(
        left(SUBSTRING(NAME, CHARINDEX(' ', NAME) + 1, LEN(NAME)), 1), ' ',
        left(SUBSTRING(NAME, LEN(NAME) - CHARINDEX(' ', REVERSE(NAME)) + 2, LEN(NAME)), 1)
    ) AS Инициалы
from
	STUDENT s;

----------------------------------------

declare @NextMonth INT = MONTH(DATEADD(MONTH, 1, GETDATE())); 

select 
    s.NAME, 
    DATEDIFF(YEAR, s.BDAY, GETDATE()) AS Age
from
    STUDENT s
where
    MONTH(BDAY) = @NextMonth

--------------------------------------------------------

declare @GroupID INT = 5;

select
    p.PDATE, 
    DATENAME(WEEKDAY, PDATE) as [День недели]
from
    PROGRESS p inner join STUDENT s on p.IDSTUDENT = s.IDSTUDENT
	inner join GROUPS g on g.IDGROUP = s.IDGROUP
where 
	p.SUBJECT = 'СУБД' and
    g.IDGROUP = @GroupID
	group by (p.PDATE);
