declare student_cursor cursor for
select p.IDSTUDENT
from PROGRESS p
join STUDENT s on p.IDSTUDENT = s.IDSTUDENT
join GROUPS g on s.IDGROUP = g.IDGROUP
where p.note < 4;
open student_cursor;
declare @idstudent int;

fetch next from student_cursor into @idstudent;
while @@fetch_status = 0
begin
    delete from PROGRESS
    where IDSTUDENT = @idstudent;
    fetch next from student_cursor into @idstudent;
end

close student_cursor;
deallocate student_cursor;

declare update_cursor cursor for
select NOTE
from PROGRESS
where idstudent = @idstudent;
open update_cursor;
declare @current_note int;
fetch next from update_cursor into @current_note;
if @@fetch_status = 0
begin
    update PROGRESS
    set NOTE = @current_note + 1
    where current of update_cursor; 
end
close update_cursor;
deallocate update_cursor;