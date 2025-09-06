use UNIVER;

declare faculty_cursor cursor for
select FACULTY, FACULTY_NAME from FACULTY;
open faculty_cursor;

declare @FACULTY char(10);
declare @FACULTY_NAME varchar(50);
fetch next from faculty_cursor into @FACULTY, @FACULTY_NAME;

while @@fetch_status = 0
begin
    if @FACULTY = 'ит'
    begin
        update FACULTY
        set FACULTY_NAME = 'обновленный факультет'
        where current of faculty_cursor; 
    end
    fetch next from faculty_cursor into @FACULTY, @FACULTY_NAME;
end

close faculty_cursor;
deallocate faculty_cursor;

--open faculty_cursor;
--fetch next from faculty_cursor into @FACULTY, @FACULTY_NAME;

--while @@fetch_status = 0
--begin
--    if @FACULTY = 'лхф'
--    begin
--        delete from GROUPS where FACULTY = 'лхф';
--        delete from PROFESSION where FACULTY = 'лхф';
--        delete from FACULTY where current of faculty_cursor;
--    end
--    fetch next from faculty_cursor into @FACULTY, @FACULTY_NAME;
--end

--close faculty_cursor;
--deallocate faculty_cursor;
select * from FACULTY;