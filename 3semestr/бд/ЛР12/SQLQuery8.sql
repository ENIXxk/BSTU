use univer;  
go
begin transaction; 
print 'внешняя транзакция начата';

begin try
    print 'внутренняя транзакция 1';
    begin transaction; 
    update auditorium 
    set auditorium_capacity = auditorium_capacity - 10 
    where auditorium_name = '1'; 
    print 'внутренняя транзакция 2';
    begin transaction;  

    insert into auditorium (auditorium, auditorium_name, auditorium_type, auditorium_capacity) 
    values ('444-1', '2', 'лк', 100);  --ошибка
    commit transaction;  
    print 'вторая вложенная транзакция завершена';

    commit transaction;
    print 'первая вложенная транзакция завершена';
    
end try
begin catch
    print 'ошибка: ' + error_message(); 
    rollback transaction;  
    print 'все транзакции откатаны';
end catch;
select * from auditorium;  
go