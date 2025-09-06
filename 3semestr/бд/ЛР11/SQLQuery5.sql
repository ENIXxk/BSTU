use UNIVER;
declare scroll_cursor cursor scroll for
select FACULTY_NAME from FACULTY;
open scroll_cursor;
declare @FACULTY_NAME varchar(50);
fetch next from scroll_cursor into @FACULTY_NAME;
print 'первая строка: ' + @FACULTY_NAME;
fetch next from scroll_cursor into @FACULTY_NAME;
print 'вторая строка: ' + @FACULTY_NAME;
fetch prior from scroll_cursor into @FACULTY_NAME;
print 'предыдущая строка: ' + @FACULTY_NAME;
fetch last from scroll_cursor into @FACULTY_NAME;
print 'последняя строка: ' + @FACULTY_NAME;
fetch first from scroll_cursor into @FACULTY_NAME;
print 'первая строка снова: ' + @FACULTY_NAME;
close scroll_cursor;
deallocate scroll_cursor;