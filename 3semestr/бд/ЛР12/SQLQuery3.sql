use UNIVER;
go
set nocount on;
begin try
    begin transaction;  
    insert into auditorium (auditorium, auditorium_name, auditorium_type, auditorium_capacity) 
    values ('401-1', '401-1', 'ЛК', 30);
    save transaction savepoint1;
    insert into auditorium_type (auditorium_type, auditorium_typename) 
    values ('ЛК', 'Дублирование'); 
    commit transaction;
end try
begin catch
    print 'Ошибка: ' + error_message();
    if xact_state() <> 0
    begin
        if @@trancount > 1
        begin
            rollback transaction savepoint1; 
            print 'Откат к контрольной точке savepoint1 выполнен.';
        end
        else
        begin
            rollback transaction;
            print 'Полный откат транзакции выполнен.';
        end
    end
    else
    begin
        print 'Транзакция уже откатилась.';
    end
end catch;

declare @count int;
set @count = (select count(*) from auditorium);
print 'Количество аудиторий в таблице после выполнения сценария: ' + cast(@count as varchar(2));
while @@trancount > 0
begin
    rollback transaction;
    print 'Остальная транзакция откатилась.';
end
set implicit_transactions off;
go
