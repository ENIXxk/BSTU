declare static_cursor cursor static for
select faculty_name from faculty;

declare dynamic_cursor cursor dynamic for
select faculty_name from faculty;
open static_cursor;
INSERT INTO faculty (FACULTY,faculty_name) VALUES ('Ќовый 1', '111'); 
INSERT INTO faculty (FACULTY,faculty_name) VALUES ('Ќовый 2', '222');
print 'статический курсор:';
declare @static_faculty varchar(50);
fetch next from static_cursor into @static_faculty;
while @@fetch_status = 0
begin
    print @static_faculty;
    fetch next from static_cursor into @static_faculty;
end;

close static_cursor;
deallocate static_cursor;
open dynamic_cursor;
print 'динамический курсор:';
declare @dynamic_faculty varchar(50);

fetch next from dynamic_cursor into @dynamic_faculty;
while @@fetch_status = 0
begin
    print @dynamic_faculty;
    fetch next from dynamic_cursor into @dynamic_faculty;
end;

close dynamic_cursor;
deallocate dynamic_cursor;
print 'данные в таблице после обновлени€:';
select * from faculty;