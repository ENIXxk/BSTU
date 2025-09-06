use UNIVER;
go
create procedure PSUBJECT as
begin
declare @numberOfRows int = (select count(*) from SUBJECT);
select * from SUBJECT;
return @numberOfRows;
end;

declare @rows int = 0;
exec @rows = PSUBJECT
print @rows
